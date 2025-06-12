using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Contracts.Abstractions.Persistence;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface ITeacherProfileRepository : IRepositoryBaseAsync<TeacherProfile, Guid>
{
	Task<TeacherProfile?> GetByUserIdAsync(Guid userId);
	Task<IEnumerable<TeacherProfile>> GetBySpecializationAsync(string specialization);
	Task<IEnumerable<TeacherProfile>> GetExperiencedTeachersAsync(int minYears);
	Task<IEnumerable<TeacherProfile>> GetIncompleteProfilesAsync();
	Task<int> CountBySpecializationAsync(string specialization);
}