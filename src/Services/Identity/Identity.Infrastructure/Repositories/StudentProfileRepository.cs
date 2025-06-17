using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Infrastructure.Abstractions.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using Sieve.Services;

namespace Identity.Infrastructure.Repositories;

public class StudentProfileRepository
    : EfRepositoryBase<ApplicationDbContext, StudentProfile, Guid>,
        IStudentProfileRepository
{
    public StudentProfileRepository(ApplicationDbContext context, ISieveProcessor sieveProcessor)
        : base(context, sieveProcessor) { }

    public async Task<StudentProfile?> GetByUserIdAsync(Guid userId)
    {
        return await FindByIdAsync(userId);
    }

    public async Task<IEnumerable<StudentProfile>> GetByMajorAsync(string major)
    {
        return await FindAsync(sp => sp.Major == major);
    }

    public async Task<IEnumerable<StudentProfile>> GetByAgeRangeAsync(int minAge, int maxAge)
    {
        var minBirthDate = DateTime.Today.AddYears(-maxAge);
        var maxBirthDate = DateTime.Today.AddYears(-minAge);

        return await FindAsync(sp =>
            sp.DateOfBirth >= minBirthDate && sp.DateOfBirth <= maxBirthDate
        );
    }

    public async Task<IEnumerable<StudentProfile>> GetIncompleteProfilesAsync()
    {
        return await FindAsync(sp =>
            string.IsNullOrWhiteSpace(sp.Major) || string.IsNullOrWhiteSpace(sp.Bio)
        );
    }

    public async Task<int> CountByMajorAsync(string major)
    {
        return await DbSet.CountAsync(sp => sp.Major == major);
    }
}
