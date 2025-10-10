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
using Microsoft.Extensions.Logging;

namespace Cart.Application.Features.Carts.Handlers
{
    public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly IProductCacheService _productCacheService;
        private readonly ICartStore _cartStore;
        private readonly ICartSyncService _cartSyncService;
        private readonly ILogger<RemoveFromCartCommandHandler> _logger;

        public RemoveFromCartCommandHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            IMediator mediator,
            ICartStore cartStore,
            ICartSyncService cartSyncService,
            ILogger<RemoveFromCartCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _productCacheService = productCacheService;
            _cartStore = cartStore;
            _cartSyncService = cartSyncService;
            _logger = logger;
        }

        public async Task<CartResponse> Handle(
            RemoveFromCartCommand request,
            CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                CartDocument? updatedCart = null;

                try
                {
                    var currentCart = await _cartStore.GetAsync(userId!, cancellationToken);
                    var existingItem = currentCart?.Items.FirstOrDefault(i => i.ProductId == request.ProductId);

                    if (existingItem != null)
                    {
                        var result = await _cartStore.MergeItemAsync(
                            userId!,
                            new CartItemDocument
                            {
                                ProductId = request.ProductId,
                                Quantity = -existingItem.Quantity, // Remove all quantity
                                OptionsKey = null
                            },
                            ifMatchEtag: null,
                            cancellationToken);

                        updatedCart = result.Cart;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to remove product {ProductId} from Redis cart for user {UserId}. Falling back to database.",
                        request.ProductId, userId);

                    await RemoveFromDatabaseCartAsync(userId!, request.ProductId, cancellationToken);
                }

                if (updatedCart != null)
                {
                    await _cartSyncService.SyncAsync(userId!, updatedCart, cancellationToken);
                }

                var getCartQuery = new GetCartQuery { UserId = userId };
                return await _mediator.Send(getCartQuery, cancellationToken);
            }
            else
            {
                // Remove from cookie cart
                try
                {
                    var updatedCartItems = await _unitOfWork.Carts.RemoveItemAndGetUpdatedCartAsync(
                        request.ProductId,
                        userId);

                    return await BuildCookieCartResponseFromMemory(updatedCartItems, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to remove product {ProductId} from cookie cart", request.ProductId);
                    throw;
                }
            }
        }

        private async Task RemoveFromDatabaseCartAsync(string userId, int productId, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new CartByUserIdSpecification(userId);
                var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (cart != null)
                {
                    var itemToRemove = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
                    if (itemToRemove != null)
                    {
                        cart.CartItems.Remove(itemToRemove);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                        _logger.LogDebug("Removed product {ProductId} from database cart for user {UserId}", productId, userId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to remove product {ProductId} from database cart for user {UserId}", productId, userId);
                throw;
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
                    TotalPrice = 0,
                    Etag = string.Empty,
                    CartVersion = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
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
                TotalPrice = totalPrice,
                Etag = string.Empty,
                CartVersion = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }
    }
}