using EventBus.Messages.Subscription;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.Queries.OrganizationSubscriptionOrders.GetExpiringSubscriptions;

namespace Order.Application.Services
{
    public interface ISubscriptionExpiryService
    {
        Task CheckAndNotifyExpiringSubscriptionsAsync(
            int warningDays = 30,
            CancellationToken cancellationToken = default);
    }

    public class SubscriptionExpiryService : ISubscriptionExpiryService
    {
        private readonly IMediator _mediator;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<SubscriptionExpiryService> _logger;

        public SubscriptionExpiryService(
            IMediator mediator,
            IPublishEndpoint publishEndpoint,
            ILogger<SubscriptionExpiryService> logger)
        {
            _mediator = mediator;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task CheckAndNotifyExpiringSubscriptionsAsync(
            int warningDays = 30,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation(
                    "Starting subscription expiry check for subscriptions expiring within {WarningDays} days",
                    warningDays);

                // Get expiring subscriptions using the query
                var query = new GetExpiringSubscriptionsQuery
                {
                    WarningDays = warningDays
                };

                var expiringSubscriptions = await _mediator.Send(query, cancellationToken);

                if (!expiringSubscriptions.Any())
                {
                    _logger.LogInformation("No expiring subscriptions found");
                    return;
                }

                _logger.LogInformation(
                    "Found {Count} expiring subscriptions",
                    expiringSubscriptions.Count);

                // Publish event for each expiring subscription
                foreach (var subscription in expiringSubscriptions)
                {
                    try
                    {
                         var @event = new SubscriptionExpiryWarningEvent(
                            subscriptionOrderId: subscription.SubscriptionOrderId,
                            organizationId: subscription.OrganizationId,
                            organizationName: subscription.OrganizationName,
                            planName: subscription.PlanName,
                            expiryDate: subscription.ExpiryDate,
                            daysUntilExpiry: subscription.DaysUntilExpiry,
                            adminUserIds: new List<string>(),
                            adminEmails: new List<string>(),
                            maxStudentSeats: subscription.MaxStudentSeats,
                            maxTeacherSeats: subscription.MaxTeacherSeats
                        );

                        await _publishEndpoint.Publish(@event, cancellationToken);

                        _logger.LogInformation(
                            "Published subscription expiry warning event for Organization {OrganizationId} " +
                            "(Subscription {SubscriptionId}, expires in {Days} days on {ExpiryDate:yyyy-MM-dd})",
                            subscription.OrganizationId,
                            subscription.SubscriptionOrderId,
                            subscription.DaysUntilExpiry,
                            subscription.ExpiryDate);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Failed to publish expiry warning event for subscription {SubscriptionId}",
                            subscription.SubscriptionOrderId);
                        // Continue with other subscriptions
                    }
                }

                _logger.LogInformation(
                    "Subscription expiry check completed. Processed {Count} subscriptions",
                    expiringSubscriptions.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during subscription expiry check");
                throw;
            }
        }
    }
}
