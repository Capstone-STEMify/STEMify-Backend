using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Repositories;
using Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Teacher entity with specialized query methods
/// Extends the base user repository with teacher-specific operations and efficient query patterns
/// </summary>
public class TeacherRepository : UserRepositoryBase<Teacher>, ITeacherRepository
{
    public TeacherRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        : base(context, userManager)
    {
    }

    // Teacher-specific query methods
    public async Task<IEnumerable<Teacher>> GetBySpecializationAsync(string specialization, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.Specialization == specialization)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> GetActiveTeachersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.Status == UserStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> GetTeachersWithSpecializationAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => !string.IsNullOrWhiteSpace(t.Specialization))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> GetTeachersWithoutSpecializationAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => string.IsNullOrWhiteSpace(t.Specialization))
            .ToListAsync(cancellationToken);
    }

    // Teacher-specific counting methods
    public async Task<int> CountBySpecializationAsync(string specialization, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.Specialization == specialization)
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountActiveTeachersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.Status == UserStatus.Active)
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountTeachersWithSpecializationAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => !string.IsNullOrWhiteSpace(t.Specialization))
            .CountAsync(cancellationToken);
    }

    // Teacher-specific validation methods
    public async Task<bool> HasTeachersWithSpecializationAsync(string specialization, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(t => t.Specialization == specialization, cancellationToken);
    }

    // Efficient query patterns for common use cases
    public async Task<IEnumerable<string>> GetDistinctSpecializationsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => !string.IsNullOrWhiteSpace(t.Specialization))
            .Select(t => t.Specialization!)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetSpecializationCountsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => !string.IsNullOrWhiteSpace(t.Specialization))
            .GroupBy(t => t.Specialization!)
            .ToDictionaryAsync(
                g => g.Key,
                g => g.Count(),
                cancellationToken);
    }

    // Override base methods for optimized teacher-specific queries
    public override async Task<IEnumerable<Teacher>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await GetActiveTeachersAsync(cancellationToken);
    }

    public override async Task<int> CountActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await CountActiveTeachersAsync(cancellationToken);
    }
}