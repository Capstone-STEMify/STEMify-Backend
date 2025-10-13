using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Application.Common.Interfaces.Stripe;
using Stripe;
using System.Configuration;

namespace Services
{
    /// <summary>
    /// Stripe implementation for customer management
    /// </summary>
    public class StripeCustomerService : ICustomerService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeCustomerService> _logger;

        public StripeCustomerService(
            IConfiguration configuration,
            ILogger<StripeCustomerService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        public async Task<string> CreateCustomerAsync(string userId)
        {
            try
            {
                _logger.LogInformation("Creating Stripe customer for user {UserId}", userId);

                var options = new CustomerCreateOptions
                {
                    Metadata = new Dictionary<string, string>
                    {
                        {"UserId", userId}
                    }
                };

                var service = new CustomerService();
                var customer = await service.CreateAsync(options);

                _logger.LogInformation("Created Stripe customer {CustomerId} for user {UserId}",
                    customer.Id, userId);

                return customer.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Stripe customer for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Customer?> GetCustomerAsync(string customerId)
        {
            try
            {
                var service = new CustomerService();
                return await service.GetAsync(customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Stripe customer {CustomerId}", customerId);
                return null;
            }
        }

        public async Task<string> GetOrCreateCustomerAsync(string userId)
        {
            try
            {
                var service = new CustomerService();

                var searchResult = await service.SearchAsync(new CustomerSearchOptions
                {
                    Query = $"metadata['UserId']:'{userId}'"
                });

                var foundCustomer = searchResult.Data.FirstOrDefault();

                if (foundCustomer != null)
                {
                    _logger.LogInformation("Found existing Stripe customer {CustomerId} by search for user {UserId}",
                        foundCustomer.Id, userId);
                    return foundCustomer.Id;
                }

                // Create new customer
                var newCustomerId = await CreateCustomerAsync(userId);

                _logger.LogInformation("Created new Stripe customer {CustomerId} for user {UserId}",
                    newCustomerId, userId);

                return newCustomerId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting or creating Stripe customer for user {UserId}", userId);
                throw;
            }
        }
    }
}

