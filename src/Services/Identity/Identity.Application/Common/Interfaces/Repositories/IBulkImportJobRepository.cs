using Contracts.Abstractions.Persistence;
using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IBulkImportJobRepository : IRepositoryBaseAsync<BulkImportJob, Guid>
{
    /// <summary>
    /// Get all jobs for an organization with pagination
    /// </summary>
    Task<List<BulkImportJob>> GetByOrganizationAsync(
        int organizationId,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get jobs that are pending processing
    /// </summary>
    Task<List<BulkImportJob>> GetPendingJobsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Count jobs by organization
    /// </summary>
    Task<int> CountByOrganizationAsync(
        int organizationId,
        CancellationToken cancellationToken = default);
}
