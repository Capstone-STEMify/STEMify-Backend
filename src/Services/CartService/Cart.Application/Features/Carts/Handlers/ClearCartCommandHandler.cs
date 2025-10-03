using Cart.Application.Common.Interfaces;
using Cart.Application.Features.Carts.Commands;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class ClearCartCommandHandler
        : IRequestHandler<ClearCartCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;

        public ClearCartCommandHandler(ICartUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CartResponse> Handle(
            ClearCartCommand request,
            CancellationToken cancellationToken
        )
        {
            return new CartResponse();
        }
    }
}
