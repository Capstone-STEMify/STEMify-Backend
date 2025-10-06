using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;
using Cart.Application.Common.Interfaces.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly ICartStore _cartStore;
        private readonly ICartSyncService _cartSyncService;

        public ClearCartCommandHandler(
            ICartUnitOfWork unitOfWork,
            IMediator mediator,
            ICartStore cartStore,
            ICartSyncService cartSyncService)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _cartStore = cartStore;
            _cartSyncService = cartSyncService;
        }

        public async Task<CartResponse> Handle(
            ClearCartCommand request,
            CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                // Clear Redis cart
                await _cartStore.RemoveAsync(userId!, cancellationToken);
                await _cartSyncService.SyncAsync(userId!, new Common.Models.CartDocument
                {
                    UserId = userId!,
                    Items = new List<Common.Models.CartItemDocument>()
                }, cancellationToken);
            }
            else
            {
                // Clear cookie cart
                await _unitOfWork.Carts.DeleteCartInCookieAsync(userId);
            }

            return new CartResponse
            {
                UserId = userId,
                TotalPrice = 0
            };
        }

        // Database clear path removed in favor of Redis store for authenticated users
    }
}