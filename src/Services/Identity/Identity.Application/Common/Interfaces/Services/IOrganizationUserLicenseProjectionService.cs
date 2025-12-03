using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Services;

public interface IOrganizationUserLicenseProjectionService
{
    Task ApplyLicenseCreatedOrUpdatedAsync(
        OrganizationUser organizationUser,
        string licenseType,
        int subscriptionOrderId,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task ApplyLicenseRevokedAsync(
        OrganizationUser organizationUser,
        string licenseType,
        int subscriptionOrderId,
        CancellationToken cancellationToken = default);
}


