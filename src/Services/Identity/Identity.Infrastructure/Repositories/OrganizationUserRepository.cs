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

    public async Task<OrganizationUser?> GetByUserAndOrganizationAndSubscriptionAsync(
        Guid userId,
        int organizationId,
        int subscriptionOrderId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(ou => ou.User)
            .FirstOrDefaultAsync(ou => ou.UserId == userId
                && ou.OrganizationId == organizationId
                && ou.SubscriptionOrderId == subscriptionOrderId,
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
                && ou.OrganizationRole == OrganizationRole.OrganizationAdmin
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
                && ou.OrganizationRole == OrganizationRole.OrganizationAdmin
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
        string? search,
        string? orderBy,
        string? status,
        string? role,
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

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(ou =>
                (ou.User.Email != null && ou.User.Email.ToLower().Contains(term)) ||
                (ou.User.UserName != null && ou.User.UserName.ToLower().Contains(term)) ||
                (ou.User.FullName != null && ou.User.FullName.ToLower().Contains(term)) ||
                (ou.User.FirstName != null && ou.User.FirstName.ToLower().Contains(term)) ||
                (ou.User.LastName != null && ou.User.LastName.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var s = status.Trim();
            if (Enum.TryParse<UserStatus>(s, true, out var parsedStatus))
            {
                query = query.Where(ou => ou.User.Status == parsedStatus);
            }
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            var r = role.Trim();
            if (Enum.TryParse<UserRole>(r, true, out var parsedRole))
            {
                query = query.Where(ou => ou.User.Role == parsedRole);
            }
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Sorting
        IOrderedQueryable<OrganizationUser> ordered;
        switch ((orderBy ?? string.Empty).Trim().ToLower())
        {
            case "fullname":
                ordered = query.OrderBy(ou => ou.User.FullName);
                break;
            case "username":
                ordered = query.OrderBy(ou => ou.User.UserName);
                break;
            case "createdat":
                ordered = query.OrderBy(ou => ou.User.CreatedAt);
                break;
            case "lastloginat":
                ordered = query.OrderByDescending(ou => ou.User.LastLoginAt);
                break;
            case "email":
            default:
                ordered = query.OrderBy(ou => ou.User.Email);
                break;
        }

        var items = await ordered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<Guid> UserIds, int TotalCount)> GetDistinctUserIdsByOrganizationAsync(
        int organizationId,
        bool activeOnly = true,
        int pageNumber = 1,
        int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(ou => ou.OrganizationId == organizationId);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        var totalCount = await query
            .Select(ou => ou.UserId)
            .Distinct()
            .CountAsync(cancellationToken);

        var userIds = await query
            .GroupBy(ou => ou.UserId)
            .OrderByDescending(g => g.Max(ou => ou.JoinedAt)) 
            .Select(g => g.Key)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (userIds, totalCount);
    }

    public async Task<List<OrganizationUser>> GetSubscriptionsForUsersAsync(
        int organizationId,
        List<Guid> userIds,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        if (userIds == null || userIds.Count == 0)
            return new List<OrganizationUser>();

        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.OrganizationId == organizationId && userIds.Contains(ou.UserId));

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        return await query
            .OrderByDescending(ou => ou.JoinedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<OrganizationUser>> GetStudentsByGroupIdAsync(
        int groupId,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.GroupId == groupId 
                      && ou.OrganizationRole == OrganizationRole.Student);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        return await query
            .OrderBy(ou => ou.User.Email)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountStudentsByGroupIdAsync(
        int groupId,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(ou => ou.GroupId == groupId 
                      && ou.OrganizationRole == OrganizationRole.Student);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Dictionary<int, int>> CountStudentsByGroupIdsAsync(
        List<int> groupIds,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        if (groupIds == null || groupIds.Count == 0)
            return new Dictionary<int, int>();

        var query = DbSet
            .Where(ou => ou.GroupId.HasValue
                      && groupIds.Contains(ou.GroupId.Value)
                      && ou.OrganizationRole == OrganizationRole.Student);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        var counts = await query
            .GroupBy(ou => ou.GroupId!.Value)
            .Select(g => new { GroupId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return counts.ToDictionary(c => c.GroupId, c => c.Count);
    }

    public async Task<Dictionary<int, List<OrganizationUser>>> GetStudentsByGroupIdsAsync(
        List<int> groupIds,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        if (groupIds == null || groupIds.Count == 0)
            return new Dictionary<int, List<OrganizationUser>>();

        var query = DbSet
            .Include(ou => ou.User)
            .Where(ou => ou.GroupId.HasValue
                      && groupIds.Contains(ou.GroupId.Value)
                      && ou.OrganizationRole == OrganizationRole.Student);

        if (activeOnly)
            query = query.Where(ou => ou.IsActive);

        var students = await query.ToListAsync(cancellationToken);

        return students
            .GroupBy(ou => ou.GroupId!.Value)
            .ToDictionary(
                g => g.Key,
                g => g
                    .OrderBy(ou => ou.User.Email)
                    .ToList());
    }

    public async Task<List<OrganizationUser>> GetByIdsAsync(
        List<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids == null || ids.Count == 0)
            return new List<OrganizationUser>();

        return await DbSet
            .Include(ou => ou.User)
            .Where(ou => ids.Contains(ou.Id))
            .ToListAsync(cancellationToken);
    }

    public Task UpdateRangeAsync(
        List<OrganizationUser> organizationUsers,
        CancellationToken cancellationToken = default)
    {
        if (organizationUsers == null || organizationUsers.Count == 0)
            return Task.CompletedTask;

        DbSet.UpdateRange(organizationUsers);
        return Task.CompletedTask;
    }
}
