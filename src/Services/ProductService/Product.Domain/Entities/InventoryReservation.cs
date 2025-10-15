using Contracts.Domains;
using Product.Domain.Enums;

namespace Product.Domain.Entities
{
    public class InventoryReservation : EntityAuditBase<int>
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public ReservationStatus ReservationStatus { get; set; } = ReservationStatus.Pending;

        // Navigation properties
        public Product Product { get; set; }
    }
}
