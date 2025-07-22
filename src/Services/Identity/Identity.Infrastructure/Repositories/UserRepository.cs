using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for User domain entity operations
/// Implements Clean Architecture repository pattern with TPT inheritance support
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<ApplicationUser?> GetByIdAsync(Guid id)
    {
        return await _userManager.FindByIdAsync(id.ToString());
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    public async Task<ApplicationUser?> GetByUserNameAsync(string userName)
    {
        return await _userManager.FindByNameAsync(userName);
    }

    public async Task<IEnumerable<ApplicationUser>> GetUsersByRoleAsync(UserRole role)
    {
        return role switch
        {
            UserRole.Teacher => await _context.Set<Teacher>().ToListAsync(),
            UserRole.Student => await _context.Set<Student>().ToListAsync(),
            _ => await _context.Set<ApplicationUser>().Where(u => u.Role == role).ToListAsync()
        };
    }

    public async Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync()
    {
        return await _context.Set<ApplicationUser>()
            .Where(u => u.Status == UserStatus.Active)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        return user != null;
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user != null;
    }

    public async Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByNameAsync(userName);
        return user != null;
    }

    public async Task<ApplicationUser> AddAsync(ApplicationUser user)
    {
        var result = await _userManager.CreateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        return user;
    }

    public async Task<ApplicationUser> UpdateAsync(ApplicationUser user)
    {
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
        return user;
    }

    public async Task DeleteAsync(ApplicationUser user)
    {
        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to delete user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found");
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to delete user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }

    public async Task<Teacher?> GetTeacherAsync(Guid userId)
    {
        return await _context.Set<Teacher>()
            .FirstOrDefaultAsync(t => t.Id == userId);
    }

    public async Task<Student?> GetStudentAsync(Guid userId)
    {
        return await _context.Set<Student>()
            .FirstOrDefaultAsync(s => s.Id == userId);
    }

    public async Task<IEnumerable<Teacher>> GetTeachersAsync()
    {
        return await _context.Set<Teacher>().ToListAsync();
    }

    public async Task<IEnumerable<Student>> GetStudentsAsync()
    {
        return await _context.Set<Student>().ToListAsync();
    }

    // Specification pattern support
    public async Task<ApplicationUser?> GetBySpecAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ApplicationUser>()
            .WithSpecification(specification)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<ApplicationUser>> ListBySpecAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ApplicationUser>()
            .WithSpecification(specification)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountBySpecAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ApplicationUser>()
            .WithSpecification(specification)
            .CountAsync(cancellationToken);
    }

    // Validation methods
    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null)
    {
        var query = _context.Set<ApplicationUser>().Where(u => u.Email == email);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<bool> IsUserNameUniqueAsync(string userName, Guid? excludeUserId = null)
    {
        var query = _context.Set<ApplicationUser>().Where(u => u.UserName == userName);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }

    // TPT-specific operations for Teacher
    public async Task<Teacher?> GetTeacherBySpecAsync(ISpecification<Teacher> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Teacher>()
            .WithSpecification(specification)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> ListTeachersBySpecAsync(ISpecification<Teacher> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Teacher>()
            .WithSpecification(specification)
            .ToListAsync(cancellationToken);
    }

    // TPT-specific operations for Student
    public async Task<Student?> GetStudentBySpecAsync(ISpecification<Student> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Student>()
            .WithSpecification(specification)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> ListStudentsBySpecAsync(ISpecification<Student> specification, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Student>()
            .WithSpecification(specification)
            .ToListAsync(cancellationToken);
    }

    // Application interface implementations
    public async Task<ApplicationUser?> FirstOrDefaultAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default)
    {
        return await GetBySpecAsync(specification, cancellationToken);
    }

    public async Task<IReadOnlyList<ApplicationUser>> GetAllAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default)
    {
        var result = await ListBySpecAsync(specification, cancellationToken);
        return result.ToList();
    }

    public async Task<int> CountAsync(ISpecification<ApplicationUser> specification, CancellationToken cancellationToken = default)
    {
        return await CountBySpecAsync(specification, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<ApplicationUser>().CountAsync(cancellationToken);
    }


}