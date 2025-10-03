using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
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
            // Remove from cookie cart
            await _unitOfWork.Carts.RemoveCourseFromCookieCartAsync(request.ProductId, request.UserId);

            // Remove from database cart if user is authenticated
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
                    var itemToRemove = cart.CartItems.FirstOrDefault(ci => ci.ProductId == request.ProductId);
                    if (itemToRemove != null)
                    {
                        cart.CartItems.Remove(itemToRemove);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                }
            }

            // Return updated cart
            var getCartQuery = new Queries.GetCartQuery { UserId = request.UserId };
            return await _mediator.Send(getCartQuery, cancellationToken);
        }
    }
}