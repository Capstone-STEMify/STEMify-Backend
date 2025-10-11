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
}
