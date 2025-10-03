using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Models;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IProductCacheService _productCacheService;
        private readonly IUserCacheService _userCacheService;

        public GetCartQueryHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            IUserCacheService userCacheService)
        {
            _unitOfWork = unitOfWork;
            _productCacheService = productCacheService;
            _userCacheService = userCacheService;
        }

        public async Task<CartResponse> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            // Dictionary to track cart items and avoid duplicates
            var cartItemsDict = new Dictionary<int, CartItemDTO>();

            // Get cookie cart
            var cookieCart = await _unitOfWork.Carts.GetCookieCartAsync(request.UserId);
            if (cookieCart != null && cookieCart.Count > 0)
            {
                foreach (var item in cookieCart)
                {
                    cartItemsDict[item.ItemId] = item;
                }
            }

            // Process authenticated user cart
            if (!string.IsNullOrEmpty(request.UserId))
            {
                if (!Guid.TryParse(request.UserId, out var userId))
                {
                    throw new Exception("Invalid user id");
                }

                var user = await _userCacheService.GetByIdAsync(userId, cancellationToken);
                if (user == null)
                {
                    throw new Exception("Invalid user id");
                }

                var spec = new CartByUserIdSpecification(request.UserId);
                var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (cart != null)
                {
                    // Merge database cart items with cookie cart
                    foreach (var item in cart.CartItems)
                    {
                        var product = await _productCacheService.GetByIdAsync(item.ProductId, cancellationToken);
                        if (product != null)
                        {
                            if (cartItemsDict.ContainsKey(item.ProductId))
                            {
                                // Item exists in cookie, merge quantities
                                cartItemsDict[item.ProductId].Quantity += item.Quantity;
                            }
                            else
                            {
                                // Add new item from database cart
                                cartItemsDict[item.ProductId] = new CartItemDTO
                                {
                                    ItemId = item.ProductId,
                                    Quantity = item.Quantity
                                };
                            }
                        }
                    }
                }
                else
                {
                    // Create new cart if doesn't exist
                    var newCart = new Domain.Entities.Cart
                    {
                        UserId = request.UserId,
                        CartItems = new List<Domain.Entities.CartItem>()
                    };
                    await _unitOfWork.Carts.AddAsync(newCart, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
            }

            // Build CartResponse
            var response = new CartResponse
            {
                UserId = request.UserId ?? string.Empty,
                TotalPrice = 0
            };

            // Map CartItemDTO to protobuf CartItem and calculate totals
            foreach (var cartItem in cartItemsDict.Values)
            {
                var product = await _productCacheService.GetByIdAsync(cartItem.ItemId, cancellationToken);
                if (product != null)
                {
                    var unitPrice = product.Price; // Assuming product has Price property
                    var subtotal = unitPrice * cartItem.Quantity;

                    response.Items.Add(new CartItemResponse
                    {
                        ProductId = cartItem.ItemId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = unitPrice,
                        Subtotal = subtotal,
                        Name = product.Name,
                        Description = product.Description,
                        ImageUrl = product.ImageUrl
                    });

                    response.TotalPrice += subtotal;
                }
            }

            return response;
        }
    }
}