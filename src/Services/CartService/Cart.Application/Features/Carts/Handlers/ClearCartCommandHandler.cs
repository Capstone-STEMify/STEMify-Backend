using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Features.Carts.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly ICartStore _cartStore;
        private readonly ICartSyncService _cartSyncService;
        private readonly ILogger<ClearCartCommandHandler> _logger;

        public ClearCartCommandHandler(
            ICartUnitOfWork unitOfWork,
            IMediator mediator,
            ICartStore cartStore,
            ICartSyncService cartSyncService,
            ILogger<ClearCartCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _cartStore = cartStore;
            _cartSyncService = cartSyncService;
            _logger = logger;
        }

        public async Task<CartResponse> Handle(
            ClearCartCommand request,
            CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                try
                {
                    await _cartStore.RemoveAsync(userId!, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to clear Redis cart for user {UserId}. Will still sync to database.", userId);
                }

                await _cartSyncService.ClearCartAsync(userId!, cancellationToken);
            }
            else
            {
                // Clear cookie cart
                try
                {
                    await _unitOfWork.Carts.DeleteCartInCookieAsync(userId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to clear cookie cart for guest user.");
                }
            }

            return new CartResponse
            {
                UserId = userId,
                TotalPrice = 0,
                Etag = string.Empty,
                CartVersion = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }
    }
}