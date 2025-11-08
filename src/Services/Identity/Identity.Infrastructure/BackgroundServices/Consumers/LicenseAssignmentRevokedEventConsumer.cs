using EventBus.Messages.License;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;  

namespace Identity.Infrastructure.BackgroundServices.Consumers;

/// <summary>
/// Syncs OrganizationUser.IsActive = false when license is revoked
/// </summary>
public class LicenseAssignmentRevokedEventConsumer : IConsumer<LicenseAssignmentRevokedEvent>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly ILogger<LicenseAssignmentRevokedEventConsumer> _logger;

    public LicenseAssignmentRevokedEventConsumer(
        IOrganizationUserRepository organizationUserRepository,
        IIdentityUnitOfWork unitOfWork,
        ILogger<LicenseAssignmentRevokedEventConsumer> logger)
    {
        _organizationUserRepository = organizationUserRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<LicenseAssignmentRevokedEvent> context)
    {
        var @event = context.Message;

        try
        {
            if (!Guid.TryParse(@event.UserId, out var userId))
            {
                _logger.LogWarning(
                    "Invalid UserId format in LicenseAssignmentRevokedEvent: {UserId}, LicenseAssignmentId: {LicenseAssignmentId}",
                    @event.UserId, @event.LicenseAssignmentId);
                return;
            }

            // Find OrganizationUser by LicenseAssignmentId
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
                        "OrganizationUser not found for LicenseAssignmentRevokedEvent - " +
                        "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}, SubscriptionOrderId: {SubscriptionOrderId}",
                        @event.LicenseAssignmentId, @event.UserId, @event.OrganizationSubscriptionOrderId);
                    return;
                }
            }

            // Sync license revocation
            orgUser.SyncLicenseRevoked(
                @event.LicenseAssignmentId.ToString(),
                @event.OrganizationSubscriptionOrderId,
                @event.LicenseType);

            await _organizationUserRepository.UpdateAsync(orgUser, context.CancellationToken);
            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation(
                "Synced OrganizationUser {OrgUserId} from LicenseAssignmentRevokedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}, IsActive: {IsActive}, Reason: {Reason}",
                orgUser.Id, @event.LicenseAssignmentId, @event.UserId, orgUser.IsActive, @event.Reason);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Operation cancelled while processing LicenseAssignmentRevokedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}. " +
                "This may occur during application shutdown.",
                @event.LicenseAssignmentId, @event.UserId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing LicenseAssignmentRevokedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}",
                @event.LicenseAssignmentId, @event.UserId);
            throw;
        }
    }
}

