using Payment.Application.Models;
using Stripe;

namespace Payment.Application.Common.Interfaces.Stripe
{
    public interface IOneTimePaymentService
    {
        /// <summary>
        /// Creates a one-time payment checkout session
        /// </summary>
        Task<OneTimePaymentResponse> CreateCheckoutSessionAsync(OneTimePaymentRequest request, string userId);

        /// <summary>
        /// Processes payment completion
        /// </summary>
        Task<StripePaymentProcessResult> ProcessPaymentCompletionAsync(PaymentCompletionRequest request);
    }
}
