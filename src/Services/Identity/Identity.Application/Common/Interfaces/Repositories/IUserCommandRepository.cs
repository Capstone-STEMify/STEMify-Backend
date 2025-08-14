using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Repositories;

/// <summary>
/// Command-only repository for User operations
/// Optimized for write scenarios and business operations
/// </summary>
public interface IUserCommandRepository
{
    // Create operations
    Task<ApplicationUser> AddAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default
    );
    Task<Student> AddStudentAsync(Student student, CancellationToken cancellationToken = default);
    Task<Teacher> AddTeacherAsync(Teacher teacher, CancellationToken cancellationToken = default);

    // Update operations
    Task<ApplicationUser> UpdateAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default
    );
    Task<Student> UpdateStudentAsync(
        Student student,
        CancellationToken cancellationToken = default
    );
    Task<Teacher> UpdateTeacherAsync(
        Teacher teacher,
        CancellationToken cancellationToken = default
    );

    // Delete operations
    Task DeleteAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Bulk operations
    Task<IEnumerable<ApplicationUser>> AddRangeAsync(
        IEnumerable<ApplicationUser> users,
        CancellationToken cancellationToken = default
    );
    Task UpdateRangeAsync(
        IEnumerable<ApplicationUser> users,
        CancellationToken cancellationToken = default
    );
    Task DeleteRangeAsync(
        IEnumerable<ApplicationUser> users,
        CancellationToken cancellationToken = default
    );
}
