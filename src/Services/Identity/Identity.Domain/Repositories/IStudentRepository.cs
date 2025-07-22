using Identity.Domain.Entities;

namespace Identity.Domain.Repositories;

/// <summary>
/// Repository interface for Student entity with specialized query methods
/// Extends the generic user repository with student-specific operations
/// </summary>
public interface IStudentRepository : IUserRepositoryBase<Student>
{
    // Student-specific query methods
    Task<IEnumerable<Student>> GetByMajorAsync(string major, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetByAgeRangeAsync(int minAge, int maxAge, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetActiveStudentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetStudentsWithMajorAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetStudentsWithoutMajorAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetAdultStudentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetMinorStudentsAsync(CancellationToken cancellationToken = default);

    // Student-specific counting methods
    Task<int> CountByMajorAsync(string major, CancellationToken cancellationToken = default);
    Task<int> CountByAgeRangeAsync(int minAge, int maxAge, CancellationToken cancellationToken = default);
    Task<int> CountActiveStudentsAsync(CancellationToken cancellationToken = default);
    Task<int> CountStudentsWithMajorAsync(CancellationToken cancellationToken = default);
    Task<int> CountAdultStudentsAsync(CancellationToken cancellationToken = default);

    // Student-specific validation methods
    Task<bool> HasStudentsWithMajorAsync(string major, CancellationToken cancellationToken = default);
    Task<bool> HasStudentsInAgeRangeAsync(int minAge, int maxAge, CancellationToken cancellationToken = default);

    // Efficient query patterns for common use cases
    Task<IEnumerable<string>> GetDistinctMajorsAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<string, int>> GetMajorCountsAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> GetAgeDistributionAsync(CancellationToken cancellationToken = default);
    Task<double> GetAverageAgeAsync(CancellationToken cancellationToken = default);
}