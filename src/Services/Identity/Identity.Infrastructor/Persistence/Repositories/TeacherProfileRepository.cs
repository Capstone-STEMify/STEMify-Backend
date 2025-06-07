using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Infrastructor.Persistence;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common;
using Contracts.Common.Interfaces;

namespace Identity.Infrastructor.Persistence.Repositories;

public class TeacherProfileRepository : RepositoryBaseAsync<TeacherProfile, Guid, ApplicationDbContext>, ITeacherProfileRepository
{
	public TeacherProfileRepository(ApplicationDbContext context, IUnitOfWork<ApplicationDbContext> unitOfWork) : base(context, unitOfWork)
	{
	}

	public async Task<TeacherProfile?> GetByUserIdAsync(Guid userId)
	{
		return await FindByCondition(tp => tp.Id == userId)
			.FirstOrDefaultAsync();
	}

	public async Task<IEnumerable<TeacherProfile>> GetBySpecializationAsync(string specialization)
	{
		return await FindByCondition(tp => tp.Specialization == specialization)
			.ToListAsync();
	}

	public async Task<IEnumerable<TeacherProfile>> GetExperiencedTeachersAsync(int minYears)
	{
		// Since TeacherProfile doesn't have YearsOfExperience property,
		// we'll return profiles older than minYears based on CreatedAt
		var cutoffDate = DateTime.UtcNow.AddYears(-minYears);
		return await FindByCondition(tp => tp.CreatedAt <= cutoffDate)
			.ToListAsync();
	}

	public async Task<IEnumerable<TeacherProfile>> GetIncompleteProfilesAsync()
	{
		return await FindByCondition(tp => string.IsNullOrWhiteSpace(tp.Specialization) || string.IsNullOrWhiteSpace(tp.Bio))
			.ToListAsync();
	}

	public async Task<int> CountBySpecializationAsync(string specialization)
	{
		return await FindByCondition(tp => tp.Specialization == specialization)
			.CountAsync();
	}
}