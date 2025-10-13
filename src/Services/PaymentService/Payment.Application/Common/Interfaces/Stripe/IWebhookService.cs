using Payment.Application.Models;

namespace Payment.Application.Common.Interfaces.Stripe
{
    public interface IWebhookService
    {
        /// <summary>
        /// Handles incoming webhook events
        /// </summary>
        Task<WebhookProcessResult> HandleWebhookAsync(string json, string signature);

        /// <summary>
        /// Validates webhook signature
        /// </summary>
        Task<bool> ValidateWebhookSignatureAsync(string json, string signature);
    }
}
