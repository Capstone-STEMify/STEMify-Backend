using Identity.Application.ReadModels;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IOrganizationUserLicenseReadRepository
{
    Task<OrganizationUserLicenseReadModel?> GetByLicenseAssignmentIdAsync(
        int licenseAssignmentId,
        CancellationToken cancellationToken = default);


    Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetByOrganizationUserIdAsync(
        Guid organizationUserId,
        CancellationToken cancellationToken = default);


    Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetActiveByOrganizationUserIdAsync(
        Guid organizationUserId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetByOrganizationIdAsync(
        int organizationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetActiveByOrganizationIdAsync(
        int organizationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetBySubscriptionOrderIdAsync(
        int subscriptionOrderId,
        CancellationToken cancellationToken = default);
}


