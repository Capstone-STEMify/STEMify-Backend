using Payment.Domain.Enums;

namespace Payment.Application.Common.Interfaces
{
    public interface IPaymentGatewayFactory
    {
        IPaymentGateway Get(PaymentProvider provider);
    }
}


