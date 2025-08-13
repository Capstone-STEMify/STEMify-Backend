using Identity.Domain.Entities;

namespace Identity.Application.Common.Interfaces.Repositories;

/// <summary>
/// Repository interface for Teacher entity following Clean Architecture pattern.
/// Extends Identity-specific base interface for consistent CRUD operations and Specification pattern support.
/// Complex queries should be handled through Specifications rather than custom repository methods.
/// </summary>
public interface ITeacherRepository : IIdentityRepositoryBase<Teacher, Guid>
{
    // Inherits all standard operations from IIdentityRepositoryBase<Teacher, Guid>:
    // - FindByIdAsync, FindOneAsync, FindAsync
    // - GetAllAsync, FirstOrDefaultAsync
    // - AddAsync, UpdateAsync, DeleteAsync, DeleteByIdAsync
    // - CountAsync, AnyAsync
    // - Specification pattern support

    // Only add methods here if they are truly Teacher-specific and cannot be handled
    // by the base interface + Specification pattern
}
