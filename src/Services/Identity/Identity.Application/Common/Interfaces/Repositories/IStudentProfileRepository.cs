using Identity.Domain.Entities;
using Contracts.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IStudentProfileRepository : IRepositoryBaseAsync<StudentProfile, Guid, DbContext>
{
	Task<StudentProfile?> GetByUserIdAsync(Guid userId);
	Task<IEnumerable<StudentProfile>> GetByMajorAsync(string major);
	Task<IEnumerable<StudentProfile>> GetByAgeRangeAsync(int minAge, int maxAge);
	Task<IEnumerable<StudentProfile>> GetIncompleteProfilesAsync();
	Task<int> CountByMajorAsync(string major);
}