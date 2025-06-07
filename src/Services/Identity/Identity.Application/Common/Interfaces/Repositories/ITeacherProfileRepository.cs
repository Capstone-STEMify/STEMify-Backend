using Identity.Domain.Entities;
using Contracts.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface ITeacherProfileRepository : IRepositoryBaseAsync<TeacherProfile, Guid, DbContext>
{
	Task<TeacherProfile?> GetByUserIdAsync(Guid userId);
	Task<IEnumerable<TeacherProfile>> GetBySpecializationAsync(string specialization);
	Task<IEnumerable<TeacherProfile>> GetExperiencedTeachersAsync(int minYears);
	Task<IEnumerable<TeacherProfile>> GetIncompleteProfilesAsync();
	Task<int> CountBySpecializationAsync(string specialization);
}