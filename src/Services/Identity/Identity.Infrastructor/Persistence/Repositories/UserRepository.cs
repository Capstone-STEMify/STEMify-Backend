using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Domain.Enums;
using Identity.Infrastructor.Persistence;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common;
using Contracts.Common.Interfaces;

namespace Identity.Infrastructor.Persistence.Repositories;

public class UserRepository : RepositoryBaseAsync<User, Guid, ApplicationDbContext>, IUserRepository
{
	public UserRepository(ApplicationDbContext context, IUnitOfWork<ApplicationDbContext> unitOfWork) : base(context, unitOfWork)
	{
	}

	public async Task<User?> GetByEmailAsync(Email email)
	{
		return await FindByCondition(u => u.Email == email)
			.FirstOrDefaultAsync();
	}

	public async Task<User?> GetByUserNameAsync(UserName userName)
	{
		return await FindByCondition(u => u.UserName == userName)
			.FirstOrDefaultAsync();
	}

	public async Task<bool> IsEmailUniqueAsync(Email email, Guid? excludeUserId = null)
	{
		var query = FindByCondition(u => u.Email == email);

		if (excludeUserId.HasValue)
		{
			query = query.Where(u => u.Id != excludeUserId.Value);
		}

		return !await query.AnyAsync();
	}

	public async Task<bool> IsUserNameUniqueAsync(UserName userName, Guid? excludeUserId = null)
	{
		var query = FindByCondition(u => u.UserName == userName);

		if (excludeUserId.HasValue)
		{
			query = query.Where(u => u.Id != excludeUserId.Value);
		}

		return !await query.AnyAsync();
	}

	public async Task<IEnumerable<User>> GetActiveUsersAsync()
	{
		return await FindByCondition(u => u.Status == UserStatus.Active)
			.ToListAsync();
	}

	public async Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role)
	{
		return await FindByCondition(u => u.Role == role)
			.ToListAsync();
	}

	public async Task<User?> GetWithProfileAsync(Guid userId)
	{
		return await FindByCondition(u => u.Id == userId)
			.Include(u => u.StudentProfile)
			.Include(u => u.TeacherProfile)
			.FirstOrDefaultAsync();
	}
}