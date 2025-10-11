using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.InventoryReservation.Queries
{
    public class GetReservationQuery : IRequest<ReserveInventoryDetail>
    {
        public int? OrderId { get; set; }
        public bool? IsExpired { get; set; }
    }
}
