using Ardalis.Specification;

namespace Order.Application.Specifications
{
    public class OrderByIdSpecification : Specification<Domain.Entities.Order>
    {
        public OrderByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(o => o.OrderItems)
                ;
        }
    }
}
