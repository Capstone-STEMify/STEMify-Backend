using Identity.Domain.Entities;

namespace Identity.Domain.Repositories;

/// <summary>
/// Repository interface for Teacher entity with specialized query methods
/// Extends the generic user repository with teacher-specific operations
/// </summary>
public interface ITeacherRepository : IUserRepositoryBase<Teacher>
{
    // Teacher-specific query methods
    Task<IEnumerable<Teacher>> GetBySpecializationAsync(string specialization, CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> GetActiveTeachersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> GetTeachersWithSpecializationAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> GetTeachersWithoutSpecializationAsync(CancellationToken cancellationToken = default);

    // Teacher-specific counting methods
    Task<int> CountBySpecializationAsync(string specialization, CancellationToken cancellationToken = default);
    Task<int> CountActiveTeachersAsync(CancellationToken cancellationToken = default);
    Task<int> CountTeachersWithSpecializationAsync(CancellationToken cancellationToken = default);

    // Teacher-specific validation methods
    Task<bool> HasTeachersWithSpecializationAsync(string specialization, CancellationToken cancellationToken = default);

    // Efficient query patterns for common use cases
    Task<IEnumerable<string>> GetDistinctSpecializationsAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<string, int>> GetSpecializationCountsAsync(CancellationToken cancellationToken = default);
}