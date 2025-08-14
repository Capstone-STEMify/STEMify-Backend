using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Common.Interfaces.Repositories;

/// <summary>
/// Query-only repository for User operations
/// Optimized for read scenarios and reporting
/// </summary>
public interface IUserQueryRepository
{
    // Basic queries
    Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApplicationUser?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );
    Task<ApplicationUser?> GetByUserNameAsync(
        string userName,
        CancellationToken cancellationToken = default
    );

    // Polymorphic queries
    Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Teacher?> GetTeacherByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Collection queries
    Task<IEnumerable<ApplicationUser>> GetUsersByRoleAsync(
        UserRole role,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync(
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<Student>> GetStudentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> GetTeachersAsync(CancellationToken cancellationToken = default);

    // Validation queries
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(
        string email,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default
    );
    Task<bool> IsUserNameUniqueAsync(
        string userName,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default
    );

    // Counting queries
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<int> CountByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
    Task<int> CountActiveUsersAsync(CancellationToken cancellationToken = default);
}
