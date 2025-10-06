using Payment.Application.Common.Interfaces;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Gateways
{
    public class PaymentGatewayFactory : IPaymentGatewayFactory
    {
        private readonly IEnumerable<IPaymentGateway> _gateways;

        public PaymentGatewayFactory(IEnumerable<IPaymentGateway> gateways)
        {
            _gateways = gateways;
        }

        public IPaymentGateway Get(PaymentProvider provider)
        {
            var gateway = _gateways.FirstOrDefault(g => g.Provider == provider);
            if (gateway is null)
                throw new InvalidOperationException($"Payment provider {provider} not supported");
            return gateway;
        }
    }
}


