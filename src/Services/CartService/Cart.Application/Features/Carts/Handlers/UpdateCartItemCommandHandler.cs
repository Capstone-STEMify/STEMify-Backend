using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class UpdateCartItemCommandHandler
    : IRequestHandler<UpdateCartItemCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;

        public UpdateCartItemCommandHandler(ICartUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CartResponse> Handle(
            UpdateCartItemCommand request,
            CancellationToken cancellationToken
        )
        {
            return new CartResponse();
        }
    }
}
