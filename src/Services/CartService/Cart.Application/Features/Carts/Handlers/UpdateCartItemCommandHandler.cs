using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Common.Models;
using Cart.Application.Features.Carts.Commands;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Specifications;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IProductCacheService _productCacheService;
        private readonly IMediator _mediator;
        private readonly ICartStore _cartStore;
        private readonly ICartSyncService _cartSyncService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<UpdateCartItemCommandHandler> _logger;

        public UpdateCartItemCommandHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            IMediator mediator,
            ICartStore cartStore,
            ICartSyncService cartSyncService,
            IHttpContextAccessor httpContextAccessor,
            ILogger<UpdateCartItemCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _productCacheService = productCacheService;
            _mediator = mediator;
            _cartStore = cartStore;
            _cartSyncService = cartSyncService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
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

            var type = product.Type?.ToLowerInvariant();
            bool isSingleQuantity = type == "plan" || type == "educational";
            if (isSingleQuantity && request.Quantity > 1)
            {
                _logger.LogInformation("For product {ProductId} ({Type}), forcing quantity to 1 (max allowed)", request.ProductId, type);
                request.Quantity = 1;
            }

            if (isAuthenticated)
            {
                CartDocument? updatedCart = null;
                try
                {
                    var currentCart = await _cartStore.GetAsync(userId!, cancellationToken);
                    var existingItem = currentCart?.Items?.FirstOrDefault(i => i.ProductId == request.ProductId);

                    if (isSingleQuantity && existingItem != null && request.Quantity > 0)
                    {
                        _logger.LogInformation("Product {ProductId} ({Type}) already exists, skipping increment beyond 1", request.ProductId, type);
                        return await _mediator.Send(new GetCartQuery { UserId = userId }, cancellationToken);
                    }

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

                    updatedCart = result.Cart;
                    await _cartSyncService.SyncAsync(userId!, updatedCart, cancellationToken);

                    return await _mediator.Send(new GetCartQuery { UserId = userId }, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to update cart in Redis for user {UserId}. Falling back to database update.", userId);

                    await UpdateDatabaseCartAsync(userId!, request.ProductId, request.Quantity, cancellationToken);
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
                var subjectId = GetGuestSubjectId();

                try
                {
                    if (isSingleQuantity)
                    {
                        var guestCart = await _cartStore.GetAsync(subjectId, cancellationToken);
                        var existingGuestItem = guestCart?.Items?.FirstOrDefault(i => i.ProductId == request.ProductId);

                        if (existingGuestItem != null && request.Quantity > 0)
                        {
                            _logger.LogInformation("Guest cart already has product {ProductId} ({Type}), skipping increment beyond 1", request.ProductId, type);
                            return await _mediator.Send(new GetCartQuery { UserId = null }, cancellationToken);
                        }
                    }

                    await _cartStore.MergeItemAsync(
                        subjectId,
                        new CartItemDocument
                        {
                            ProductId = request.ProductId,
                            Quantity = request.Quantity,
                            OptionsKey = null
                        },
                        ifMatchEtag: null,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to update guest cart in Redis for session {SubjectId}. Falling back to cookie cart.", subjectId);

                    await _unitOfWork.Carts.UpdateCookieCartItemAsync(request.ProductId, null, request.Quantity);
                }

                var getCartQuery = new GetCartQuery { UserId = null };
                return await _mediator.Send(getCartQuery, cancellationToken);
            }
        }

        private string GetGuestSubjectId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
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
            try
            {
                // Get or create cart
                var spec = new CartByUserIdSpecification(userId);
                var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (cart == null)
                {
                    if (quantityChange <= 0)
                    {
                        _logger.LogDebug("Skipping cart creation for user {UserId} - quantity change is non-positive", userId);
                        return;
                    }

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
                        _logger.LogDebug("Removed product {ProductId} from cart for user {UserId}", productId, userId);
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
                    _logger.LogDebug("Added product {ProductId} with quantity {Quantity} to cart for user {UserId}",
                        productId, quantityChange, userId);
                }
                // If quantityChange is negative and item doesn't exist, do nothing

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update database cart for user {UserId}, product {ProductId}", userId, productId);
                throw;
            }
        }
    }
}