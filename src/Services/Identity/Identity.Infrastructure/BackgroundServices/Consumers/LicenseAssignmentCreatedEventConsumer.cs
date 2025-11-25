using EventBus.Messages.License;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.BackgroundServices.Consumers;

/// <summary>
/// Syncs OrganizationUser license information when license is created/reserved
/// </summary>
public class LicenseAssignmentCreatedEventConsumer : IConsumer<LicenseAssignmentCreatedEvent>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly ILogger<LicenseAssignmentCreatedEventConsumer> _logger;

    public LicenseAssignmentCreatedEventConsumer(
        IOrganizationUserRepository organizationUserRepository,
        IIdentityUnitOfWork unitOfWork,
        ILogger<LicenseAssignmentCreatedEventConsumer> logger)
    {
        _organizationUserRepository = organizationUserRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<LicenseAssignmentCreatedEvent> context)
    {
        var @event = context.Message;

        try
        {
            if (!Guid.TryParse(@event.UserId, out var userId))
            {
                _logger.LogWarning(
                    "Invalid UserId format in LicenseAssignmentCreatedEvent: {UserId}, LicenseAssignmentId: {LicenseAssignmentId}",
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
                    ou.SubscriptionOrderId == @event.OrganizationSubscriptionOrderId);

                if (orgUser != null)
                {
                    orgUser.SyncLicenseFromAssignment(
                        @event.LicenseAssignmentId.ToString(),
                        @event.OrganizationSubscriptionOrderId,
                        @event.LicenseType,
                        isActive: @event.Status == "Active" || @event.Status == "Pending");

                    await _organizationUserRepository.UpdateAsync(orgUser, context.CancellationToken);
                    await _unitOfWork.SaveChangesAsync(context.CancellationToken);

                    _logger.LogInformation(
                        "Synced existing OrganizationUser {OrgUserId} from LicenseAssignmentCreatedEvent - " +
                        "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}",
                        orgUser.Id, @event.LicenseAssignmentId, @event.UserId);
                }
                else
                {
                    _logger.LogDebug(
                        "OrganizationUser not found for LicenseAssignmentCreatedEvent - " +
                        "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}. " +
                        "This is expected for bulk provisioning flow where OrganizationUser is created later.",
                        @event.LicenseAssignmentId, @event.UserId);
                }
            }
            else
            {
               orgUser.SyncLicenseFromAssignment(
                    @event.LicenseAssignmentId.ToString(),
                    @event.OrganizationSubscriptionOrderId,
                    @event.LicenseType,
                    isActive: @event.Status == "Active" || @event.Status == "Pending");

                await _organizationUserRepository.UpdateAsync(orgUser, context.CancellationToken);
                await _unitOfWork.SaveChangesAsync(context.CancellationToken);

                _logger.LogInformation(
                    "Synced OrganizationUser {OrgUserId} from LicenseAssignmentCreatedEvent - " +
                    "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}, Status: {Status}",
                    orgUser.Id, @event.LicenseAssignmentId, @event.UserId, @event.Status);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Operation cancelled while processing LicenseAssignmentCreatedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}. " +
                "This may occur during application shutdown.",
                @event.LicenseAssignmentId, @event.UserId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing LicenseAssignmentCreatedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}",
                @event.LicenseAssignmentId, @event.UserId);
            throw;
        }
    }
}

