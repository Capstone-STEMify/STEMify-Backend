using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Student entity following Clean Architecture pattern
/// Extends the base Identity repository with simple interface implementation
/// Complex queries should be handled through Specifications rather than custom repository methods
/// </summary>
public class StudentRepository : IdentityRepositoryBase<Student, Guid>, IStudentRepository
{
    public StudentRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        : base(context, userManager)
    {
    }

    // All CRUD operations and Specification pattern support are inherited from IdentityRepositoryBase
    // Complex queries should be handled through Specifications rather than custom repository methods
    // This follows Clean Architecture principles and maintains consistency with Classroom service
}
