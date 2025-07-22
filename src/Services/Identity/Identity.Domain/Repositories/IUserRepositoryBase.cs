using Ardalis.Specification;
using Identity.Domain.Entities;

namespace Identity.Domain.Repositories;

/// <summary>
/// Generic repository interface for TPT entities inheriting from ApplicationUser
/// Provides common CRUD operations and polymorphic query support
/// </summary>
/// <typeparam name="T">Entity type that inherits from ApplicationUser</typeparam>
public interface IUserRepositoryBase<T> where T : ApplicationUser
{
    // Basic CRUD operations
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<T?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<T?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Specification pattern support for polymorphic queries
    Task<T?> GetBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> ListBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);
    Task<int> CountBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);
    Task<bool> AnyBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);

    // Validation methods
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
    Task<bool> IsUserNameUniqueAsync(string userName, Guid? excludeUserId = null, CancellationToken cancellationToken = default);

    // Common filtering methods
    Task<IEnumerable<T>> GetActiveUsersAsync(CancellationToken cancellationToken = default);
    Task<int> CountActiveUsersAsync(CancellationToken cancellationToken = default);
    Task<int> CountAllAsync(CancellationToken cancellationToken = default);
}