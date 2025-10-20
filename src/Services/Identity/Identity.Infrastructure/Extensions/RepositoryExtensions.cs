using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Infrastructure.Extensions;

/// <summary>
/// Repository pattern service registration extensions
/// Following Clean Architecture repository abstraction principles
/// </summary>
public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // Unit of Work Pattern
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        // Repository Pattern - Clean Architecture with TPT support
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITeacherRepository, TeacherRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<IJobRoleRepository, JobRoleRepository>();

        // Base repository implementation is now handled through inheritance

        return services;
    }
}
