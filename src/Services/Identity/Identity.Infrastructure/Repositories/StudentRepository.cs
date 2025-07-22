using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Repositories;
using Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Student entity with specialized query methods
/// Extends the base user repository with student-specific operations and efficient query patterns
/// </summary>
public class StudentRepository : UserRepositoryBase<Student>, IStudentRepository
{
    public StudentRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        : base(context, userManager)
    {
    }

    // Student-specific query methods
    public async Task<IEnumerable<Student>> GetByMajorAsync(string major, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => s.Major == major)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetByAgeRangeAsync(int minAge, int maxAge, CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var maxBirthDate = today.AddYears(-minAge);
        var minBirthDate = today.AddYears(-maxAge - 1);

        return await _dbSet
            .Where(s => s.DateOfBirth <= maxBirthDate && s.DateOfBirth > minBirthDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetActiveStudentsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => s.Status == UserStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetStudentsWithMajorAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => !string.IsNullOrWhiteSpace(s.Major))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetStudentsWithoutMajorAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => string.IsNullOrWhiteSpace(s.Major))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetAdultStudentsAsync(CancellationToken cancellationToken = default)
    {
        var adultBirthDate = DateTime.Today.AddYears(-18);

        return await _dbSet
            .Where(s => s.DateOfBirth <= adultBirthDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetMinorStudentsAsync(CancellationToken cancellationToken = default)
    {
        var adultBirthDate = DateTime.Today.AddYears(-18);

        return await _dbSet
            .Where(s => s.DateOfBirth > adultBirthDate)
            .ToListAsync(cancellationToken);
    }

    // Student-specific counting methods
    public async Task<int> CountByMajorAsync(string major, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => s.Major == major)
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountByAgeRangeAsync(int minAge, int maxAge, CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var maxBirthDate = today.AddYears(-minAge);
        var minBirthDate = today.AddYears(-maxAge - 1);

        return await _dbSet
            .Where(s => s.DateOfBirth <= maxBirthDate && s.DateOfBirth > minBirthDate)
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountActiveStudentsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => s.Status == UserStatus.Active)
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountStudentsWithMajorAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => !string.IsNullOrWhiteSpace(s.Major))
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAdultStudentsAsync(CancellationToken cancellationToken = default)
    {
        var adultBirthDate = DateTime.Today.AddYears(-18);

        return await _dbSet
            .Where(s => s.DateOfBirth <= adultBirthDate)
            .CountAsync(cancellationToken);
    }

    // Student-specific validation methods
    public async Task<bool> HasStudentsWithMajorAsync(string major, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(s => s.Major == major, cancellationToken);
    }

    public async Task<bool> HasStudentsInAgeRangeAsync(int minAge, int maxAge, CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var maxBirthDate = today.AddYears(-minAge);
        var minBirthDate = today.AddYears(-maxAge - 1);

        return await _dbSet
            .AnyAsync(s => s.DateOfBirth <= maxBirthDate && s.DateOfBirth > minBirthDate, cancellationToken);
    }

    // Efficient query patterns for common use cases
    public async Task<IEnumerable<string>> GetDistinctMajorsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => !string.IsNullOrWhiteSpace(s.Major))
            .Select(s => s.Major!)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetMajorCountsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => !string.IsNullOrWhiteSpace(s.Major))
            .GroupBy(s => s.Major!)
            .ToDictionaryAsync(
                g => g.Key,
                g => g.Count(),
                cancellationToken);
    }

    public async Task<Dictionary<int, int>> GetAgeDistributionAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;

        var students = await _dbSet
            .Select(s => s.DateOfBirth)
            .ToListAsync(cancellationToken);

        return students
            .Select(dob => CalculateAge(dob, today))
            .GroupBy(age => age)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<double> GetAverageAgeAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;

        var birthDates = await _dbSet
            .Select(s => s.DateOfBirth)
            .ToListAsync(cancellationToken);

        if (birthDates.Count == 0)
            return 0;

        var ages = birthDates.Select(dob => CalculateAge(dob, today));
        return ages.Average();
    }

    // Override base methods for optimized student-specific queries
    public override async Task<IEnumerable<Student>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await GetActiveStudentsAsync(cancellationToken);
    }

    public override async Task<int> CountActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await CountActiveStudentsAsync(cancellationToken);
    }

    // Helper method for age calculation
    private static int CalculateAge(DateTime dateOfBirth, DateTime referenceDate)
    {
        var age = referenceDate.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > referenceDate.AddYears(-age)) age--;
        return age;
    }
}