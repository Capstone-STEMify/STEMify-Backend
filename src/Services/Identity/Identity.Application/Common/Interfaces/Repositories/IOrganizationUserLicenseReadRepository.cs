using Identity.Application.ReadModels;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IOrganizationUserLicenseReadRepository
{
    Task<OrganizationUserLicenseReadModel?> GetByOrganizationUserIdAsync(
        Guid organizationUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetByOrganizationIdAsync(
        int organizationId,
        CancellationToken cancellationToken = default);
}


