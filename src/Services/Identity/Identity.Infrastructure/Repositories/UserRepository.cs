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

    public async Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _userManager.FindByIdAsync(id.ToString());
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    public async Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _userManager.FindByNameAsync(userName);
    }

    public async Task<IEnumerable<ApplicationUser>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        return role switch
        {
            UserRole.Teacher => await _context.Set<Teacher>().ToListAsync(cancellationToken),
            UserRole.Student => await _context.Set<Student>().ToListAsync(cancellationToken),
            _ => await _context.Set<ApplicationUser>().Where(u => u.Role == role).ToListAsync(cancellationToken)
        };
    }

    public async Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<ApplicationUser>()
            .Where(u => u.Status == UserStatus.Active)
            .ToListAsync(cancellationToken);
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

    public async Task<ApplicationUser> AddAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.CreateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        return user;
    }

    public async Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }

    public async Task DeleteAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        await DeleteAsync(user.Id, cancellationToken);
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

    public async Task<Teacher?> GetTeacherByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Teacher>()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Student>()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> GetTeachersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Teacher>().ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetStudentsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Student>().ToListAsync(cancellationToken);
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
    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<ApplicationUser>().Where(u => u.Email == email);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> IsUserNameUniqueAsync(string userName, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<ApplicationUser>().Where(u => u.UserName == userName);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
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
}