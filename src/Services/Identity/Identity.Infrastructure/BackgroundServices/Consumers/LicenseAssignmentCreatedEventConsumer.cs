using EventBus.Messages.License;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Interfaces.Services;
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
    private readonly IOrganizationUserLicenseProjectionService _licenseProjectionService;
    private readonly ILogger<LicenseAssignmentCreatedEventConsumer> _logger;

    public LicenseAssignmentCreatedEventConsumer(
        IOrganizationUserRepository organizationUserRepository,
        IIdentityUnitOfWork unitOfWork,
        IOrganizationUserLicenseProjectionService licenseProjectionService,
        ILogger<LicenseAssignmentCreatedEventConsumer> logger)
    {
        _organizationUserRepository = organizationUserRepository;
        _unitOfWork = unitOfWork;
        _licenseProjectionService = licenseProjectionService;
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

            var orgUsers = await _organizationUserRepository.GetByUserIdAsync(
                userId,
                activeOnly: false,
                context.CancellationToken);

            var orgUser = orgUsers.FirstOrDefault();

            if (orgUser == null)
            {
                _logger.LogDebug(
                    "OrganizationUser not found for LicenseAssignmentCreatedEvent - " +
                    "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}. " +
                    "This is expected for bulk provisioning flow where OrganizationUser is created later.",
                    @event.LicenseAssignmentId, @event.UserId);
                return;
            }

            await _licenseProjectionService.ApplyLicenseCreatedOrUpdatedAsync(
                orgUser,
                @event.LicenseType,
                @event.OrganizationSubscriptionOrderId,
                isActive: @event.Status == "Active" || @event.Status == "Pending",
                context.CancellationToken);

            _logger.LogInformation(
                "Updated license projection for OrganizationUser {OrgUserId} from LicenseAssignmentCreatedEvent - " +
                "LicenseAssignmentId: {LicenseAssignmentId}, UserId: {UserId}, Status: {Status}",
                orgUser.Id, @event.LicenseAssignmentId, @event.UserId, @event.Status);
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

