using Order.Application.Services;

namespace Hangfire.API.Jobs
{
    
    public class SubscriptionExpiryJob 
    {
        private readonly ISubscriptionExpiryService _subscriptionExpiryService;
        private readonly ILogger<SubscriptionExpiryJob> _logger;

        public SubscriptionExpiryJob(
            ISubscriptionExpiryService subscriptionExpiryService,
            ILogger<SubscriptionExpiryJob> logger)
        {
            _subscriptionExpiryService = subscriptionExpiryService;
            _logger = logger;
        }

        /// <summary>
        /// Check subscriptions expiring within 30 days and send notifications
        /// Runs daily at 9:00 AM UTC
        /// </summary>
        public async Task CheckExpiringSubscriptions30DaysAsync()
        {
            _logger.LogInformation("SubscriptionExpiryJob: Starting 30-day expiry check");

            try
            {
                await _subscriptionExpiryService.CheckAndNotifyExpiringSubscriptionsAsync(
                    warningDays: 30,
                    cancellationToken: CancellationToken.None);

                _logger.LogInformation("SubscriptionExpiryJob: Completed 30-day expiry check");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SubscriptionExpiryJob: Error during 30-day expiry check");
                throw;
            }
        }

        
        public async Task CheckExpiringSubscriptions7DaysAsync()
        {
            _logger.LogInformation("SubscriptionExpiryJob: Starting 7-day expiry check");

            try
            {
                await _subscriptionExpiryService.CheckAndNotifyExpiringSubscriptionsAsync(
                    warningDays: 7,
                    cancellationToken: CancellationToken.None);

                _logger.LogInformation("SubscriptionExpiryJob: Completed 7-day expiry check");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SubscriptionExpiryJob: Error during 7-day expiry check");
                throw;
            }
        }

        public async Task CheckExpiringSubscriptions1DayAsync()
        {
            _logger.LogInformation("SubscriptionExpiryJob: Starting 1-day expiry check");

            try
            {
                await _subscriptionExpiryService.CheckAndNotifyExpiringSubscriptionsAsync(
                    warningDays: 1,
                    cancellationToken: CancellationToken.None);

                _logger.LogInformation("SubscriptionExpiryJob: Completed 1-day expiry check");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SubscriptionExpiryJob: Error during 1-day expiry check");
                throw;
            }
        }
    }
}
