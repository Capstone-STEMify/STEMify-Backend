using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.ReadModels;
using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

public class OrganizationUserLicenseReadRepository : IOrganizationUserLicenseReadRepository
{
    private readonly ApplicationDbContext _dbContext;

    public OrganizationUserLicenseReadRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<OrganizationUserLicenseReadModel?> GetByOrganizationUserIdAsync(
        Guid organizationUserId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return await _dbContext.OrganizationUserLicenseReadModels
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == organizationUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<OrganizationUserLicenseReadModel>> GetByOrganizationIdAsync(
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return await _dbContext.OrganizationUserLicenseReadModels
            .AsNoTracking()
            .Where(x => x.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }
}


