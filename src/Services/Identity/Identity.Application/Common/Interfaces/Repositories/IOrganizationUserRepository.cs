using Contracts.Abstractions.Persistence;
using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IOrganizationUserRepository : IRepositoryBaseAsync<OrganizationUser, Guid>
{
    /// <summary>
    /// Get organization user by user ID and organization ID
    /// </summary>
    Task<OrganizationUser?> GetByUserAndOrganizationAsync(
        Guid userId,
        int organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all users in an organization
    /// </summary>
    Task<List<OrganizationUser>> GetByOrganizationAsync(
        int organizationId,
        bool activeOnly = true,
        int pageNumber = 1,
        int pageSize = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all organizations for a user
    /// </summary>
    Task<List<OrganizationUser>> GetByUserIdAsync(
        Guid userId,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if user is member of organization
    /// </summary>
    Task<bool> IsUserInOrganizationAsync(
        Guid userId,
        int organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if user is admin of organization
    /// </summary>
    Task<bool> IsUserOrganizationAdminAsync(
        Guid userId,
        int organizationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Count users in organization
    /// </summary>
    Task<int> CountByOrganizationAsync(
        int organizationId,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);
}
