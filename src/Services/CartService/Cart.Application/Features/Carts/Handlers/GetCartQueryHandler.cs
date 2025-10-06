using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Specifications;
using MediatR;
using System.Security.Cryptography;
using System.Text;
using Shared.Protos.Cart;
using Shared.Protos.Product;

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
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                // Get cart from database for authenticated users
                return await GetDatabaseCartAsync(userId, cancellationToken);
            }
            else
            {
                // Get cart from cookie for guest users
                return await GetCookieCartAsync(userId, cancellationToken);
            }
        }

        private async Task<CartResponse> GetDatabaseCartAsync(string userId, CancellationToken cancellationToken)
        {
            // Get cart from database
            var spec = new CartByUserIdSpecification(userId);
            var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

            if (cart == null || !cart.CartItems.Any())
            {
                return new CartResponse
                {
                    UserId = userId,
                    TotalPrice = 0,
                    Etag = ComputeEtag(userId, Array.Empty<CartItemResponse>(), 0),
                    CartVersion = (cart?.LastModifiedDate?.ToUnixTimeSeconds() ?? cart?.CreatedDate.ToUnixTimeSeconds()) ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };
            }

            // Get product details from cache
            var productIds = cart.CartItems.Select(ci => ci.ProductId).ToList();
            var products = new List<ProductResponse>();
            foreach (var productId in productIds)
            {
                var product = await _productCacheService.GetByIdAsync(productId, cancellationToken);
                if (product != null)
                    products.Add(product);
            }

            var cartItemResponses = new List<CartItemResponse>();
            double totalPrice = 0;

            foreach (var cartItem in cart.CartItems)
            {
                var product = products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                if (product != null)
                {
                    var subtotal = product.Price * cartItem.Quantity;
                    totalPrice += subtotal;

                    cartItemResponses.Add(new CartItemResponse
                    {
                        ProductId = cartItem.ProductId,
                        Name = product.Name,
                        Description = product.Description ?? string.Empty,
                        ImageUrl = product.ImageUrl ?? string.Empty,
                        Quantity = cartItem.Quantity,
                        UnitPrice = product.Price,
                        Subtotal = subtotal
                    });
                }
            }

            var response = new CartResponse
            {
                UserId = userId,
                Items = { cartItemResponses },
                TotalPrice = totalPrice
            };

            // Prefer DB timestamps for version when available
            response.CartVersion = (cart.LastModifiedDate?.ToUnixTimeSeconds() ?? cart.CreatedDate.ToUnixTimeSeconds());
            response.Etag = ComputeEtag(userId, cartItemResponses, totalPrice);

            return response;
        }

        private async Task<CartResponse> GetCookieCartAsync(string userId, CancellationToken cancellationToken)
        {
            // Get cart items from cookie
            var cookieCartItems = await _unitOfWork.Carts.GetCookieCartAsync(userId);

            if (!cookieCartItems.Any())
            {
                return new CartResponse
                {
                    UserId = string.IsNullOrEmpty(userId) ? null : userId,
                    TotalPrice = 0,
                    Etag = ComputeEtag(userId ?? string.Empty, Array.Empty<CartItemResponse>(), 0),
                    CartVersion = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };
            }

            // Get product details from cache
            var productIds = cookieCartItems.Select(ci => ci.ItemId).ToList();
            var products = new List<ProductResponse>();
            foreach (var productId in productIds)
            {
                var product = await _productCacheService.GetByIdAsync(productId, cancellationToken);
                if (product != null)
                    products.Add(product);
            }

            var cartItemResponses = new List<CartItemResponse>();
            double totalPrice = 0;

            foreach (var cookieItem in cookieCartItems)
            {
                var product = products.FirstOrDefault(p => p.Id == cookieItem.ItemId);
                if (product != null)
                {
                    var subtotal = product.Price * cookieItem.Quantity;
                    totalPrice += subtotal;

                    cartItemResponses.Add(new CartItemResponse
                    {
                        ProductId = cookieItem.ItemId,
                        Name = product.Name,
                        Description = product.Description ?? string.Empty,
                        ImageUrl = product.ImageUrl ?? string.Empty,
                        Quantity = cookieItem.Quantity,
                        UnitPrice = product.Price,
                        Subtotal = subtotal
                    });
                }
            }

            var guestResponse = new CartResponse
            {
                UserId = string.IsNullOrEmpty(userId) ? null : userId,
                Items = { cartItemResponses },
                TotalPrice = totalPrice
            };

            // For guest carts, derive version from content hash timestamp fallback
            guestResponse.Etag = ComputeEtag(userId ?? string.Empty, cartItemResponses, totalPrice);
            guestResponse.CartVersion = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            return guestResponse;
        }

        private static string ComputeEtag(string userId, IEnumerable<CartItemResponse> items, double totalPrice)
        {
            var sb = new StringBuilder();
            sb.Append(userId);
            foreach (var i in items.OrderBy(x => x.ProductId))
            {
                sb.Append('|').Append(i.ProductId).Append(':').Append(i.Quantity).Append(':').Append(i.UnitPrice).Append(':').Append(i.Subtotal);
            }
            sb.Append("|total:").Append(totalPrice);

            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            return Convert.ToHexString(hash);
        }
    }
}