using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Domain.Enums;
using Contracts.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IUserRepository : IRepositoryBaseAsync<User, Guid, DbContext>
{
	Task<User?> GetByEmailAsync(Email email);
	Task<User?> GetByUserNameAsync(UserName userName);
	Task<bool> IsEmailUniqueAsync(Email email, Guid? excludeUserId = null);
	Task<bool> IsUserNameUniqueAsync(UserName userName, Guid? excludeUserId = null);
	Task<IEnumerable<User>> GetActiveUsersAsync();
	Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role);
	Task<User?> GetWithProfileAsync(Guid userId);
}