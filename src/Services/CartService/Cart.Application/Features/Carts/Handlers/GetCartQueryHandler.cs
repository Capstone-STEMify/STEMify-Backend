using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Features.Carts.Queries;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IProductCacheService _productCacheService;

        public GetCartQueryHandler(ICartUnitOfWork unitOfWork, IProductCacheService productCacheService)
        {
            _unitOfWork = unitOfWork;
            _productCacheService = productCacheService;
        }

        public async Task<CartResponse> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            var spec = new CartByUserIdSpecification(request.UserId);

            var cart = await _unitOfWork.Carts
                .FirstOrDefaultAsync(spec, cancellationToken);

            if (cart == null)
            {
                cart = new Domain.Entities.Cart()
                {
                    UserId = request.UserId,
                };
                await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return new CartResponse
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Status = cart.Status.ToString(),
                CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        cart.CreatedDate
                    ),
                LastModifiedDate =
                        cart.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                cart.LastModifiedDate.Value
                            )
                            : null,
                //Items = { cart.CartItems.Select(ci => new Shared.Protos.Cart.CartItem
                //{
                //    ProductId = ci.ProductId,
                //    Quantity = ci.Quantity,
                //    UnitPrice = (double)ci.UnitPrice,
                //    Subtotal = (double)(ci.UnitPrice * ci.Quantity)
                //}) },
                //TotalPrice = (double)cart.CartItems.Sum(ci => ci.UnitPrice * ci.Quantity)
            };
        }
    }
}
