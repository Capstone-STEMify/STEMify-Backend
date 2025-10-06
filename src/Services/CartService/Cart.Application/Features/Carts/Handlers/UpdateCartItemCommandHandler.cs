using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Features.Carts.Commands;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Models;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;
using Shared.Protos.Product;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Common.Models;

namespace Cart.Application.Features.Carts.Handlers
{
    public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IProductCacheService _productCacheService;
        private readonly IMediator _mediator;
        private readonly ICartStore _cartStore;
        private readonly ICartSyncService _cartSyncService;

        public UpdateCartItemCommandHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            IMediator mediator,
            ICartStore cartStore,
            ICartSyncService cartSyncService)
        {
            _unitOfWork = unitOfWork;
            _productCacheService = productCacheService;
            _mediator = mediator;
            _cartStore = cartStore;
            _cartSyncService = cartSyncService;
        }

        public async Task<CartResponse> Handle(
            UpdateCartItemCommand request,
            CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            // Validate product exists
            var product = await _productCacheService.GetByIdAsync(request.ProductId, cancellationToken);
            if (product == null)
            {
                throw new ArgumentException($"Product with ID {request.ProductId} not found");
            }

            if (isAuthenticated)
            {
                var result = await _cartStore.MergeItemAsync(
                    userId!,
                    new CartItemDocument
                    {
                        ProductId = request.ProductId,
                        Quantity = request.Quantity,
                        OptionsKey = null
                    },
                    ifMatchEtag: null,
                    cancellationToken);

                await _cartSyncService.SyncAsync(userId!, result.Cart, cancellationToken);

                var getCartQuery = new GetCartQuery { UserId = request.UserId };
                return await _mediator.Send(getCartQuery, cancellationToken);
            }
            else
            {
                // Update cookie cart for guest users
                var updatedCartItems = await _unitOfWork.Carts.UpdateCookieCartItemAsync(
                    request.ProductId,
                    userId,
                    request.Quantity);

                // Build and return response from updated data
                return await BuildCookieCartResponseFromMemory(updatedCartItems, cancellationToken);
            }
        }

        private async Task<CartResponse> BuildCookieCartResponseFromMemory(
            List<CartItemDTO> cartItems,
            CancellationToken cancellationToken)
        {
            if (!cartItems.Any())
            {
                return new CartResponse
                {
                    UserId = null,
                    TotalPrice = 0
                };
            }

            var productIds = cartItems.Select(ci => ci.ItemId).ToList();
            var products = new List<ProductResponse>();
            foreach (var productId in productIds)
            {
                var product = await _productCacheService.GetByIdAsync(productId, cancellationToken);
                if (product != null)
                    products.Add(product);
            }

            var cartItemResponses = new List<CartItemResponse>();
            double totalPrice = 0;

            foreach (var cartItem in cartItems)
            {
                var product = products.FirstOrDefault(p => p.Id == cartItem.ItemId);
                if (product != null)
                {
                    var subtotal = product.Price * cartItem.Quantity;
                    totalPrice += subtotal;

                    cartItemResponses.Add(new CartItemResponse
                    {
                        ProductId = cartItem.ItemId,
                        Name = product.Name,
                        Description = product.Description ?? string.Empty,
                        ImageUrl = product.ImageUrl ?? string.Empty,
                        Quantity = cartItem.Quantity,
                        UnitPrice = product.Price,
                        Subtotal = subtotal
                    });
                }
            }

            return new CartResponse
            {
                UserId = null,
                Items = { cartItemResponses },
                TotalPrice = totalPrice
            };
        }

        // Database update path removed in favor of Redis store for authenticated users
    }
}