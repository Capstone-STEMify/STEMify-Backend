using Stripe;

namespace Payment.Application.Common.Interfaces.Stripe
{
    public interface ICustomerService
    {
        /// <summary>
        /// Creates a new customer
        /// </summary>
        Task<string> CreateCustomerAsync(string userId);

        /// <summary>
        /// Gets customer by ID
        /// </summary>
        Task<Customer?> GetCustomerAsync(string customerId);

        /// <summary>
        /// Gets or creates customer for user
        /// </summary>
        Task<string> GetOrCreateCustomerAsync(string userId);
    }
}
