using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.Component.Commands;
using Product.Application.Specifications;
using Product.Domain.Entities;
using Shared.Protos.Product;

namespace Product.Application.Features.Component.Handlers
{
    public class ReleaseReservationCommandHandler : IRequestHandler<ReleaseReservationCommand>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public ReleaseReservationCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ReleaseReservationCommand request, CancellationToken cancellationToken)
        {
            var spec = new InventoryReservationByOrderIdSpecification(request.OrderId);

            var reservations = await _unitOfWork.InventoryReservations
                .GetAllAsync(spec, cancellationToken);
            if (reservations == null || !reservations.Any())
            {
                throw new KeyNotFoundException(
                    $"No reservations found for Order ID {request.OrderId}."
                );
            }

            foreach (var r in reservations)
            {
                r.ReservationStatus = Domain.Enums.ReservationStatus.Released;

                // restore stock
                var product = await _unitOfWork.Products.FindByIdAsync(r.ProductId, cancellationToken);

                if (product != null)
                    if (product is KitProduct kit)
                        kit.StockQuantity += r.Quantity;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
