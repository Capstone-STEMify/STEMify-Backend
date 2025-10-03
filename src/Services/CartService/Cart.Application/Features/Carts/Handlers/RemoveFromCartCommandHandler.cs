// RemoveFromCartCommandHandler.cs
using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public RemoveFromCartCommandHandler(
            ICartUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task<CartResponse> Handle(
            RemoveFromCartCommand request,
            CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var isAuthenticated = !string.IsNullOrEmpty(userId);

            if (isAuthenticated)
            {
                // Remove from database cart
                await RemoveFromDatabaseCartAsync(userId, request.ProductId, cancellationToken);
            }
            else
            {
                // Remove from cookie cart
                await _unitOfWork.Carts.RemoveItemFromCookieCartAsync(request.ProductId, userId);
            }

            // Return updated cart
            var getCartQuery = new GetCartQuery { UserId = request.UserId };
            return await _mediator.Send(getCartQuery, cancellationToken);
        }

        private async Task RemoveFromDatabaseCartAsync(string userId, int productId, CancellationToken cancellationToken)
        {
            var spec = new CartByUserIdSpecification(userId);
            var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

            if (cart == null)
                return;

            var itemToRemove = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (itemToRemove != null)
            {
                cart.CartItems.Remove(itemToRemove);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
    }
}