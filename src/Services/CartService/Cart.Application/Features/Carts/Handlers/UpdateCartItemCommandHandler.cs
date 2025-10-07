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
using Microsoft.AspNetCore.Http;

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
                // Guest: use guest_sid subjectId from HttpContext via header
                var subjectId = GetGuestSubjectId();
                var result = await _cartStore.MergeItemAsync(
                    subjectId,
                    new CartItemDocument
                    {
                        ProductId = request.ProductId,
                        Quantity = request.Quantity,
                        OptionsKey = null
                    },
                    ifMatchEtag: null,
                    cancellationToken);

                // Use GetCartQuery to build enriched response
                var getCartQuery = new GetCartQuery { UserId = null };
                return await _mediator.Send(getCartQuery, cancellationToken);
            }
        }

        private static string GetGuestSubjectId()
        {
            var httpContext = new HttpContextAccessor().HttpContext;
            var sid = httpContext?.Items["GuestSid"] as string
                ?? httpContext?.Request.Headers["X-Session-Id"].ToString();
            if (string.IsNullOrEmpty(sid))
            {
                throw new InvalidOperationException("Guest session id not found. Ensure gateway cookie middleware is enabled.");
            }
            return sid;
        }

        private async Task UpdateDatabaseCartAsync(string userId, int productId, int quantityChange, CancellationToken cancellationToken)
        {
            // Get or create cart
            var spec = new CartByUserIdSpecification(userId);
            var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

            if (cart == null)
            {
                // Create new cart
                cart = new Domain.Entities.Cart
                {
                    UserId = userId,
                    CartItems = new List<Domain.Entities.CartItem>()
                };
                await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            // Check if item already exists
            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (existingItem != null)
            {
                // Increment or decrement the quantity
                existingItem.Quantity += quantityChange;

                // Remove item if quantity becomes 0 or negative
                if (existingItem.Quantity <= 0)
                {
                    cart.CartItems.Remove(existingItem);
                }
            }
            else if (quantityChange > 0)
            {
                // Add new item only if quantityChange is positive
                var newItem = new Domain.Entities.CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantityChange
                };
                cart.CartItems.Add(newItem);
            }
            // If quantityChange is negative and item doesn't exist, do nothing

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}