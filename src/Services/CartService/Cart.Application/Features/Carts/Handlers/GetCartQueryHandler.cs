using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Common.Models;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Specifications;
using MediatR;
using System.Security.Cryptography;
using System.Text;
using Shared.Protos.Cart;
using Shared.Protos.Product;
using Microsoft.Extensions.Logging;

namespace Cart.Application.Features.Carts.Handlers
{
    public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IProductCacheService _productCacheService;
        private readonly ICartStore _cartStore;
        private readonly ILogger<GetCartQueryHandler> _logger;

        public GetCartQueryHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            ICartStore cartStore,
            ILogger<GetCartQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _productCacheService = productCacheService;
            _cartStore = cartStore;
            _logger = logger;
        }

        public async Task<CartResponse> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                // Redis-first for authenticated users; fallback to DB if missing or on error
                CartDocument? redisCart = null;
                try
                {
                    redisCart = await _cartStore.GetAsync(userId!, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to retrieve cart from Redis for user {UserId}. Falling back to database.", userId);
                }

                if (redisCart != null)
                {
                    return await BuildResponseFromDocumentAsync(userId!, redisCart, cancellationToken);
                }

                var dbResponse = await GetDatabaseCartAsync(userId!, cancellationToken);

                // Populate Redis for faster subsequent reads (TTL managed by store defaults)
                try
                {
                    var doc = new CartDocument
                    {
                        CartId = dbResponse.CartId,
                        UserId = dbResponse.UserId,
                        Items = dbResponse.Items
                            .Select(i => new CartItemDocument
                            {
                                ProductId = i.ProductId,
                                Quantity = i.Quantity,
                                OptionsKey = null
                            }).ToList(),
                        RuleId = null,
                        UpdatedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    };
                    await _cartStore.PutAsync(userId!, doc, ttl: null, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to populate Redis cache for user {UserId}. Continuing with database response.", userId);
                }

                return dbResponse;
            }
            else
            {
                // Get cart from cookie for guest users
                return await GetCookieCartAsync(userId ?? string.Empty, cancellationToken);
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
                CartId = cart.Id,
                UserId = userId,
                Items = { cartItemResponses },
                TotalPrice = totalPrice
            };

            // Prefer DB timestamps for version when available
            response.CartVersion = (cart.LastModifiedDate?.ToUnixTimeSeconds() ?? cart.CreatedDate.ToUnixTimeSeconds());
            response.Etag = ComputeEtag(userId, cartItemResponses, totalPrice);

            return response;
        }

        private async Task<CartResponse> BuildResponseFromDocumentAsync(string userId, CartDocument doc, CancellationToken cancellationToken)
        {
            var productIds = doc.Items.Select(ci => ci.ProductId).ToList();
            var products = new List<ProductResponse>();
            foreach (var productId in productIds)
            {
                var product = await _productCacheService.GetByIdAsync(productId, cancellationToken);
                if (product != null)
                    products.Add(product);
            }

            var cartItemResponses = new List<CartItemResponse>();
            double totalPrice = 0;
            foreach (var item in doc.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    var subtotal = product.Price * item.Quantity;
                    totalPrice += subtotal;
                    cartItemResponses.Add(new CartItemResponse
                    {
                        ProductId = item.ProductId,
                        Name = product.Name,
                        Description = product.Description ?? string.Empty,
                        ImageUrl = product.ImageUrl ?? string.Empty,
                        Quantity = item.Quantity,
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

            response.CartVersion = doc.UpdatedAtUnix;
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