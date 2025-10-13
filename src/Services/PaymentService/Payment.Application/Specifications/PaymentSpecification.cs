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
    
    public class PaymentBySessionIdSpecification : Specification<Domain.Entities.Payment>
    {
        public PaymentBySessionIdSpecification(string id)
        {
            Query.Where(c => c.SessionId == id);
        }
    }
    
    public class PaymentByPaymentIntentIdSpecification : Specification<Domain.Entities.Payment>
    {
        public PaymentByPaymentIntentIdSpecification(string id)
        {
            Query.Where(c => c.PaymentIntentId == id);
        }
    }
}
