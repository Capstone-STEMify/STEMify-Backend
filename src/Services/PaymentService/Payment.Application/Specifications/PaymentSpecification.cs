using Ardalis.Specification;

namespace Payment.Application.Specifications
{
    public class PaymentByIdSpecification : Specification<Domain.Entities.Payment>
    {
        public PaymentByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id);
        }
    }
}
