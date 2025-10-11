using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.Component.Commands;
using Product.Application.Specifications;

namespace Product.Application.Features.InventoryReservation.Handlers
{
    public class ConfirmReservationCommandHandler
        : IRequestHandler<ConfirmReservationCommand>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public ConfirmReservationCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            ConfirmReservationCommand request,
            CancellationToken cancellationToken
        )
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
                r.ReservationStatus = Domain.Enums.ReservationStatus.Confirmed;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
