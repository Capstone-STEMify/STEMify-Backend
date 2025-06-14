using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Data;
using Infrastructure.Abstractions.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using Sieve.Services;

namespace Identity.Infrastructure.Repositories;

public class UserRepository : EfRepositoryBase<ApplicationDbContext, User, Guid>, IUserRepository
{
    public UserRepository(ApplicationDbContext context, ISieveProcessor sieveProcessor) : base(context, sieveProcessor)
    {
    }

    public async Task<User?> GetByEmailAsync(Email email)
    {
        return await FindOneAsync(u => u.Email == email);
    }

    public async Task<User?> GetByUserNameAsync(UserName userName)
    {
        return await FindOneAsync(u => u.UserName == userName);
    }

    public async Task<bool> IsEmailUniqueAsync(Email email, Guid? excludeUserId = null)
    {
        if (excludeUserId.HasValue)
        {
            return !await AnyAsync(u => u.Email == email && u.Id != excludeUserId.Value);
        }

        return !await AnyAsync(u => u.Email == email);
    }

    public async Task<bool> IsUserNameUniqueAsync(UserName userName, Guid? excludeUserId = null)
    {
        if (excludeUserId.HasValue)
        {
            return !await AnyAsync(u => u.UserName == userName && u.Id != excludeUserId.Value);
        }

        return !await AnyAsync(u => u.UserName == userName);
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        return await FindAsync(u => u.Status == UserStatus.Active);
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role)
    {
        return await FindAsync(u => u.Role == role);
    }

    public async Task<User?> GetWithProfileAsync(Guid userId)
    {
        // For complex queries with includes, we can still use DbSet directly
        return await DbSet
            .Where(u => u.Id == userId)
            .Include(u => u.StudentProfile)
            .Include(u => u.TeacherProfile)
            .FirstOrDefaultAsync();
    }
}