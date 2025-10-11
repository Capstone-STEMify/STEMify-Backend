using Ardalis.Specification;
using Product.Domain.Entities;

namespace Product.Application.Specifications
{
    public class InventoryReservationByOrderIdSpecification : Specification<InventoryReservation>
    {
        public InventoryReservationByOrderIdSpecification(int id)
        {
            Query.Where(c => c.OrderId == id);
        }
    }

    public class InventoryReservationByOrderIdAndStatusSpecification : Specification<InventoryReservation>
    {
        public InventoryReservationByOrderIdAndStatusSpecification(int? orderId, bool? isExpired)
        {
            if (orderId != null)
            {
                Query.Where(r => r.OrderId == orderId.Value);
            }

            if (isExpired != null)
            {
                if (isExpired.Value)
                {
                    Query.Where(r => r.ExpiresAt != null && r.ExpiresAt <= DateTime.UtcNow);
                }
                else
                {
                    Query.Where(r => r.ExpiresAt == null || r.ExpiresAt > DateTime.UtcNow);
                }
            }
        }
    }
}
