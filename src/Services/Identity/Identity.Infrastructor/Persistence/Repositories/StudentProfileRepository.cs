using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Infrastructor.Persistence;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Common;
using Contracts.Common.Interfaces;

namespace Identity.Infrastructor.Persistence.Repositories;

public class StudentProfileRepository : RepositoryBaseAsync<StudentProfile, Guid, ApplicationDbContext>, IStudentProfileRepository
{
	public StudentProfileRepository(ApplicationDbContext context, IUnitOfWork<ApplicationDbContext> unitOfWork) : base(context, unitOfWork)
	{
	}

	public async Task<StudentProfile?> GetByUserIdAsync(Guid userId)
	{
		return await FindByCondition(sp => sp.Id == userId)
			.FirstOrDefaultAsync();
	}

	public async Task<IEnumerable<StudentProfile>> GetByMajorAsync(string major)
	{
		return await FindByCondition(sp => sp.Major == major)
			.ToListAsync();
	}

	public async Task<IEnumerable<StudentProfile>> GetByAgeRangeAsync(int minAge, int maxAge)
	{
		var minBirthDate = DateTime.Today.AddYears(-maxAge);
		var maxBirthDate = DateTime.Today.AddYears(-minAge);

		return await FindByCondition(sp => sp.DateOfBirth >= minBirthDate && sp.DateOfBirth <= maxBirthDate)
			.ToListAsync();
	}

	public async Task<IEnumerable<StudentProfile>> GetIncompleteProfilesAsync()
	{
		return await FindByCondition(sp => string.IsNullOrWhiteSpace(sp.Major) || string.IsNullOrWhiteSpace(sp.Bio))
			.ToListAsync();
	}

	public async Task<int> CountByMajorAsync(string major)
	{
		return await FindByCondition(sp => sp.Major == major)
			.CountAsync();
	}
}