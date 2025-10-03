using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;

        public RemoveFromCartCommandHandler(ICartUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CartResponse> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
        {
            return new CartResponse();
        }
    }
}
