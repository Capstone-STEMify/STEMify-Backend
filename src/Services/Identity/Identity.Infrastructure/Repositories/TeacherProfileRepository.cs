using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Infrastructure.Abstractions.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using Sieve.Services;

namespace Identity.Infrastructure.Repositories;

public class TeacherProfileRepository
    : EfRepositoryBase<ApplicationDbContext, TeacherProfile, Guid>,
        ITeacherProfileRepository
{
    public TeacherProfileRepository(ApplicationDbContext context, ISieveProcessor sieveProcessor)
        : base(context, sieveProcessor) { }

    public async Task<TeacherProfile?> GetByUserIdAsync(Guid userId)
    {
        return await FindByIdAsync(userId);
    }

    public async Task<IEnumerable<TeacherProfile>> GetBySpecializationAsync(string specialization)
    {
        return await FindAsync(tp => tp.Specialization == specialization);
    }

    public async Task<IEnumerable<TeacherProfile>> GetExperiencedTeachersAsync(int minYears)
    {
        // Since TeacherProfile doesn't have YearsOfExperience property,
        // we'll return profiles older than minYears based on CreatedAt
        var cutoffDate = DateTime.UtcNow.AddYears(-minYears);
        return await FindAsync(tp => tp.CreatedAt <= cutoffDate);
    }

    public async Task<IEnumerable<TeacherProfile>> GetIncompleteProfilesAsync()
    {
        return await FindAsync(tp =>
            string.IsNullOrWhiteSpace(tp.Specialization) || string.IsNullOrWhiteSpace(tp.Bio)
        );
    }

    public async Task<int> CountBySpecializationAsync(string specialization)
    {
        return await DbSet.CountAsync(tp => tp.Specialization == specialization);
    }
}
