using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Repositories;
using Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

/// <summary>
/// Base repository implementation for TPT entities inheriting from ApplicationUser
/// Provides common CRUD operations with TPT support and proper entity tracking
/// </summary>
/// <typeparam name="T">Entity type that inherits from ApplicationUser</typeparam>
public class UserRepositoryBase<T> : IUserRepositoryBase<T> where T : ApplicationUser
{
    protected readonly ApplicationDbContext _context;
    protected readonly UserManager<ApplicationUser> _userManager;
    protected readonly DbSet<T> _dbSet;

    public UserRepositoryBase(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
        _dbSet = context.Set<T>();
    }

    // Basic CRUD operations
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync([id], cancellationToken);
    }

    public virtual async Task<T?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public virtual async Task<T?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.UserName == userName, cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        // For TPT entities, we need to use UserManager for proper Identity integration
        var result = await _userManager.CreateAsync(entity);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create user: {errors}");
        }

        return entity;
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        // Update using UserManager for proper Identity integration
        var result = await _userManager.UpdateAsync(entity);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to update user: {errors}");
        }
    }

    public virtual async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.DeleteAsync(entity);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to delete user: {errors}");
        }
    }

    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found");
        }

        await DeleteAsync(entity, cancellationToken);
    }

    // Specification pattern support for polymorphic queries
    public virtual async Task<T?> GetBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await _dbSet.WithSpecification(specification).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> ListBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await _dbSet.WithSpecification(specification).ToListAsync(cancellationToken);
    }

    public virtual async Task<int> CountBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await _dbSet.WithSpecification(specification).CountAsync(cancellationToken);
    }

    public virtual async Task<bool> AnyBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await _dbSet.WithSpecification(specification).AnyAsync(cancellationToken);
    }

    // Validation methods
    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.Id == id, cancellationToken);
    }

    public virtual async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.Email == email, cancellationToken);
    }

    public virtual async Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.UserName == userName, cancellationToken);
    }

    public virtual async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(u => u.Email == email);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    public virtual async Task<bool> IsUserNameUniqueAsync(string userName, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(u => u.UserName == userName);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    // Common filtering methods
    public virtual async Task<IEnumerable<T>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.Status == UserStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<int> CountActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.Status == UserStatus.Active)
            .CountAsync(cancellationToken);
    }

    public virtual async Task<int> CountAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(cancellationToken);
    }
}