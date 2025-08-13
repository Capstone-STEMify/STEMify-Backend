using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Repositories;

/// <summary>
/// Query-only repository for Student-specific operations
/// Optimized for student-related read scenarios
/// </summary>
public interface IStudentQueryRepository
{
    // Basic student queries
    Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Student?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default);

    // Student-specific queries
    Task<IEnumerable<Student>> GetByMajorAsync(
        string major,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<Student>> GetByAgeRangeAsync(
        int minAge,
        int maxAge,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<Student>> GetActiveStudentsAsync(
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<Student>> GetStudentsWithMajorAsync(
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<Student>> GetStudentsWithoutMajorAsync(
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<Student>> GetAdultStudentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetMinorStudentsAsync(CancellationToken cancellationToken = default);

    // Counting queries
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<int> CountByMajorAsync(string major, CancellationToken cancellationToken = default);
    Task<int> CountByAgeRangeAsync(
        int minAge,
        int maxAge,
        CancellationToken cancellationToken = default
    );
    Task<int> CountActiveStudentsAsync(CancellationToken cancellationToken = default);
    Task<int> CountStudentsWithMajorAsync(CancellationToken cancellationToken = default);
    Task<int> CountAdultStudentsAsync(CancellationToken cancellationToken = default);

    // Validation queries
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasStudentsWithMajorAsync(
        string major,
        CancellationToken cancellationToken = default
    );
    Task<bool> HasStudentsInAgeRangeAsync(
        int minAge,
        int maxAge,
        CancellationToken cancellationToken = default
    );

    // Analytics queries
    Task<IEnumerable<string>> GetDistinctMajorsAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<string, int>> GetMajorCountsAsync(
        CancellationToken cancellationToken = default
    );
    Task<Dictionary<int, int>> GetAgeDistributionAsync(
        CancellationToken cancellationToken = default
    );
    Task<double> GetAverageAgeAsync(CancellationToken cancellationToken = default);
}
