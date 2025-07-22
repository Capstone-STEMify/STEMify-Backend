using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IUserRepository
{
    // Basic CRUD operations
    Task<ApplicationUser?> GetByIdAsync(Guid id);
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task<ApplicationUser?> GetByUserNameAsync(string userName);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null);
    Task<bool> IsUserNameUniqueAsync(string userName, Guid? excludeUserId = null);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
    Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync();
    Task<IEnumerable<ApplicationUser>> GetUsersByRoleAsync(UserRole role);
    Task<Teacher?> GetTeacherAsync(Guid userId);
    Task<Student?> GetStudentAsync(Guid userId);
    Task<IEnumerable<Teacher>> GetTeachersAsync();
    Task<IEnumerable<Student>> GetStudentsAsync();
    Task<ApplicationUser> AddAsync(ApplicationUser user);
    Task<ApplicationUser> UpdateAsync(ApplicationUser user);
    Task DeleteAsync(ApplicationUser user);

    // Specification pattern methods (temporary compatibility)
    Task<ApplicationUser?> FirstOrDefaultAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationUser>> GetAllAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default);
    Task<int> CountAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
