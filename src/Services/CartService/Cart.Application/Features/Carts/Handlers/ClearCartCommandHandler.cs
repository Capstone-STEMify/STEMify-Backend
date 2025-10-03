using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public ClearCartCommandHandler(
            ICartUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task<CartResponse> Handle(
            ClearCartCommand request,
            CancellationToken cancellationToken)
        {
            // Clear cookie cart
            await _unitOfWork.Carts.DeleteCartInCookieAsync(request.UserId);

            // Clear database cart if user is authenticated
            if (!string.IsNullOrEmpty(request.UserId))
            {
                if (!Guid.TryParse(request.UserId, out var userId))
                {
                    throw new Exception("Invalid user id");
                }

                var spec = new CartByUserIdSpecification(request.UserId);
                var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (cart != null)
                {
                    // Clear all cart items
                    cart.CartItems.Clear();
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
            }

            // Return empty cart
            return new CartResponse
            {
                UserId = request.UserId ?? string.Empty,
                TotalPrice = 0
            };
        }
    }
}