using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Infrastructure.Data;
using Infrastructure.Abstractions.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using Sieve.Services;

namespace Identity.Infrastructure.Repositories;

public class OrganizationUserRepository : EfRepositoryBase<ApplicationDbContext, OrganizationUser, Guid>, IOrganizationUserRepository
{
    public OrganizationUserRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor)
        : base(dbContext, sieveProcessor)
    {
    }

   
    public async Task<OrganizationUser?> GetByUserAndOrganizationAsync(
        Guid userId,
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(ou => ou.User)
            .FirstOrDefaultAsync(ou => ou.UserId == userId
                && ou.OrganizationId == organizationId,
                cancellationToken);
    }

   
    public async Task<bool> IsUserInOrganizationAsync(
        Guid userId,
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(ou => ou.UserId == userId
                && ou.OrganizationId == organizationId
                && ou.IsActive,
                cancellationToken);
    }

   
    public async Task<List<OrganizationUser>> GetByUserIdAsync(
        Guid userId,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.UserId == userId);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        return await query
            .OrderByDescending(ou => ou.JoinedAt)
            .ToListAsync(cancellationToken);
    }

    
    public async Task<List<OrganizationUser>> GetByOrganizationAsync(
        int organizationId,
        bool activeOnly = true,
        int pageNumber = 1,
        int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.OrganizationId == organizationId);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        return await query
            .OrderByDescending(ou => ou.JoinedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

   
    public async Task<bool> IsUserOrganizationAdminAsync(
        Guid userId,
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(ou => ou.UserId == userId
                && ou.OrganizationId == organizationId
                && (ou.OrganizationRole == OrganizationRole.Admin || ou.OrganizationRole == OrganizationRole.Owner)
                && ou.IsActive,
                cancellationToken);
    }

   
    public async Task<int> CountByOrganizationAsync(
        int organizationId,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(ou => ou.OrganizationId == organizationId);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        return await query.CountAsync(cancellationToken);
    }

    public async Task<List<OrganizationUser>> GetByOrganizationAndRoleAsync(
        int organizationId,
        OrganizationRole role,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.OrganizationId == organizationId
                && ou.OrganizationRole == role
                && ou.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<OrganizationUser>> GetOrganizationAdminsAsync(
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.OrganizationId == organizationId
                && (ou.OrganizationRole == OrganizationRole.Admin || ou.OrganizationRole == OrganizationRole.Owner)
                && ou.IsActive)
            .ToListAsync(cancellationToken);
    }

    
    public async Task<int> CountActiveUsersAsync(
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .CountAsync(ou => ou.OrganizationId == organizationId && ou.IsActive,
                cancellationToken);
    }

   
    public async Task<List<OrganizationUser>> GetByLicenseTypeAsync(
        int organizationId,
        string licenseType,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.OrganizationId == organizationId
                && ou.LicenseType == licenseType
                && ou.IsActive)
            .ToListAsync(cancellationToken);
    }


    public async Task<OrganizationUser?> GetByLicenseAssignmentIdAsync(
        string licenseAssignmentId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(ou => ou.User)
            .FirstOrDefaultAsync(ou => ou.LicenseAssignmentId == licenseAssignmentId,
                cancellationToken);
    }

    public async Task<(List<OrganizationUser> Items, int TotalCount)> SearchBySubscriptionOrderIdAsync(
        int subscriptionOrderId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.SubscriptionOrderId == subscriptionOrderId && ou.IsActive);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(ou => ou.User.Email)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<OrganizationUser> Items, int TotalCount)> SearchByLicenseTypeAsync(
        string licenseType,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.LicenseType == licenseType && ou.IsActive);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(ou => ou.User.Email)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<OrganizationUser> Items, int TotalCount)> SearchAsync(
        int? subscriptionOrderId,
        string? licenseType,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.IsActive);

        if (subscriptionOrderId.HasValue)
        {
            var id = subscriptionOrderId.Value;
            query = query.Where(ou => ou.SubscriptionOrderId == id);
        }

        if (!string.IsNullOrWhiteSpace(licenseType))
        {
            query = query.Where(ou => ou.LicenseType == licenseType);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(ou => ou.User.Email)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
