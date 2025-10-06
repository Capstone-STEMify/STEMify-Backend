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
    public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly IProductCacheService _productCacheService;
        private readonly ICartStore _cartStore;
        private readonly ICartSyncService _cartSyncService;

        public RemoveFromCartCommandHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            IMediator mediator,
            ICartStore cartStore,
            ICartSyncService cartSyncService)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _productCacheService = productCacheService;
            _cartStore = cartStore;
            _cartSyncService = cartSyncService;
        }

        public async Task<CartResponse> Handle(
            RemoveFromCartCommand request,
            CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                // Remove from Redis cart by merging negative quantity
                var result = await _cartStore.MergeItemAsync(
                    userId!,
                    new CartItemDocument
                    {
                        ProductId = request.ProductId,
                        Quantity = -Math.Abs(1),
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
                // Remove from cookie cart
                var updatedCartItems = await _unitOfWork.Carts.RemoveItemAndGetUpdatedCartAsync(
                    request.ProductId,
                    userId);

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

        // Database removal path removed in favor of Redis store for authenticated users
    }
}