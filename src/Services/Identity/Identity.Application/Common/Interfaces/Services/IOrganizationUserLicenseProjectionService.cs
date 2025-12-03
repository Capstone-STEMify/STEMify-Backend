using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Services;

public interface IOrganizationUserLicenseProjectionService
{
    Task ApplyLicenseCreatedOrUpdatedAsync(
        OrganizationUser organizationUser,
        int licenseAssignmentId,
        string licenseType,
        int subscriptionOrderId,
        bool isActive,
        DateTime assignedAt,
        CancellationToken cancellationToken = default);

    Task ApplyLicenseRevokedAsync(
        int licenseAssignmentId,
        CancellationToken cancellationToken = default);
}


