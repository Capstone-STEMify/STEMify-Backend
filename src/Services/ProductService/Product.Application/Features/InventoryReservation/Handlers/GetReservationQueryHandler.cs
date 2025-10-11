using Google.Protobuf.WellKnownTypes;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.InventoryReservation.Queries;
using Product.Application.Specifications;
using Shared.Protos.Product;

namespace Product.Application.Features.InventoryReservation.Handlers
{
    public class GetReservationQueryHandler : IRequestHandler<GetReservationQuery, ReserveInventoryDetail>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public GetReservationQueryHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ReserveInventoryDetail> Handle(
            GetReservationQuery request,
            CancellationToken cancellationToken
        )
        {
            if (request.OrderId == null && request.IsExpired == null)
            {
                return null;
            }

            var spec = new InventoryReservationByOrderIdAndStatusSpecification(request.OrderId, request.IsExpired);
            var reservations = await _unitOfWork.InventoryReservations
                .GetAllAsync(spec, cancellationToken);

            var reservation = reservations?.FirstOrDefault();
            if (reservation == null)
            {
                return null;
            }

            return new ReserveInventoryDetail
            {
                Id = reservation.Id,
                OrderId = reservation.OrderId,
                ProductId = reservation.ProductId,
                Quantity = reservation.Quantity,
                ExpiresAt = reservation.ExpiresAt.HasValue
                    ? Timestamp.FromDateTime(reservation.ExpiresAt.Value.ToUniversalTime())
                    : null,
                ReservationStatus = reservation.ReservationStatus.ToString()
            };
        }
    }
}