using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Domain.Repositories;

/// <summary>
/// Repository interface for ApplicationUser and its derived types (TPT pattern)
/// Follows Clean Architecture principles - repository interfaces belong in Domain layer
/// </summary>
public interface IUserRepository
{
    // Base ApplicationUser operations
    Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
    Task<IEnumerable<ApplicationUser>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
    Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

    // Specification pattern support
    Task<ApplicationUser?> GetBySpecAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default);
    Task<IEnumerable<ApplicationUser>> ListBySpecAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default);
    Task<int> CountBySpecAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default);

    // Validation methods
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
    Task<bool> IsUserNameUniqueAsync(string userName, Guid? excludeUserId = null, CancellationToken cancellationToken = default);

    // CRUD operations
    Task<ApplicationUser> AddAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task DeleteAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // TPT-specific operations for Teacher
    Task<Teacher?> GetTeacherByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> GetTeachersAsync(CancellationToken cancellationToken = default);
    Task<Teacher?> GetTeacherBySpecAsync(ISpecification<Teacher> specification, CancellationToken cancellationToken = default);
    Task<IEnumerable<Teacher>> ListTeachersBySpecAsync(ISpecification<Teacher> specification, CancellationToken cancellationToken = default);

    // TPT-specific operations for Student
    Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetStudentsAsync(CancellationToken cancellationToken = default);
    Task<Student?> GetStudentBySpecAsync(ISpecification<Student> specification, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> ListStudentsBySpecAsync(ISpecification<Student> specification, CancellationToken cancellationToken = default);
}