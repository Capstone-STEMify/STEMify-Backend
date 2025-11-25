using EventBus.Messages.License;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.BackgroundServices.Consumers;

/// <summary>
/// Syncs OrganizationUser.IsActive and license information when license is activated
/// </summary>
public class LicenseAssignmentActivatedEventConsumer : IConsumer<LicenseAssignmentActivatedEvent>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly ILogger<LicenseAssignmentActivatedEventConsumer> _logger;

    public LicenseAssignmentActivatedEventConsumer(
        IOrganizationUserRepository organizationUserRepository,
        IIdentityUnitOfWork unitOfWork,
        ILogger<LicenseAssignmentActivatedEventConsumer> logger)
    {
        _organizationUserRepository = organizationUserRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<LicenseAssignmentActivatedEvent> context)
    {
        var @event = context.Message;

        try
        {
           if (!Guid.TryParse(@event.UserId, out var userId))
            {
                _logger.LogWarning(
                    "Invalid UserId format in LicenseAssignmentActivatedEvent: {UserId}, LicenseAssignmentId: {LicenseAssignmentId}",
                    @event.UserId, @event.LicenseAssignmentId);
                return;
            }

           var orgUser = await _organizationUserRepository.GetByLicenseAssignmentIdAsync(
                @event.LicenseAssignmentId.ToString(),
                context.CancellationToken);

            if (orgUser == null)
            {
                var orgUsers = await _organizationUserRepository.GetByUserIdAsync(userId, activeOnly: false, context.CancellationToken);
                orgUser = orgUsers.FirstOrDefault(ou => 
                    ou.SubscriptionOrderId == @event.OrganizationSubscriptionOrderId &&
                    ou.LicenseAssignmentId == @event.LicenseAssignmentId.ToString());

                if (orgUser == null)
                {
                    _logger.LogWarning(
                        "OrganizationUser not found for LicenseAssignmentActivatedEvent - " +
                        "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}, SubscriptionOrderId: {SubscriptionOrderId}",
                        @event.LicenseAssignmentId, @event.UserId, @event.OrganizationSubscriptionOrderId);
                    return;
                }
            }

            orgUser.SyncLicenseActivated(
                @event.LicenseAssignmentId.ToString(),
                @event.OrganizationSubscriptionOrderId,
                @event.LicenseType);

            await _organizationUserRepository.UpdateAsync(orgUser, context.CancellationToken);
            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation(
                "Synced OrganizationUser {OrgUserId} from LicenseAssignmentActivatedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}, IsActive: {IsActive}",
                orgUser.Id, @event.LicenseAssignmentId, @event.UserId, orgUser.IsActive);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Operation cancelled while processing LicenseAssignmentActivatedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}. " +
                "This may occur during application shutdown.",
                @event.LicenseAssignmentId, @event.UserId);
            throw; 
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing LicenseAssignmentActivatedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}",
                @event.LicenseAssignmentId, @event.UserId);
            throw;
        }
    }
}

