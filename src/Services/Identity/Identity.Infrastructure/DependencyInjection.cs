using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Identity;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Infrastructure.Common;
using Contracts.Common.Interfaces;
using Sieve.Services;

namespace Identity.Infrastructure;

/// <summary>
/// Infrastructure layer dependency injection configuration
/// Following Jason Taylor Clean Architecture pattern
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database Context Configuration
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            // Smart connection strategy (support both Aspire and Standalone)
            var connectionString = GetConnectionString(configuration);

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly("Identity.Infrastructure");
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
            });

            // Enable OpenIddict entities
            options.UseOpenIddict<Guid>();
        });

        // Sieve for filtering, sorting, and pagination
        services.AddScoped<ISieveProcessor, SieveProcessor>();

        // Domain Events
        // services.AddScoped<IDomainEventsAccessor, DomainEventsAccessor>();
        // services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

        // Unit of Work & Repository Pattern
        // services.AddScoped<IEfUnitOfWork<ApplicationDbContext>, EfUnitOfWork<ApplicationDbContext>>();
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();
        services.AddScoped<ITeacherProfileRepository, TeacherProfileRepository>();

        // Identity Framework Configuration
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // OpenIddict Configuration
        services.AddOpenIddict()
            .AddCore(options =>
            {
                options.UseEntityFrameworkCore()
                    .UseDbContext<ApplicationDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            })
            .AddServer(options =>
            {
                options.SetAuthorizationEndpointUris("/connect/authorize")
                    .SetTokenEndpointUris("/connect/token")
                    .SetUserInfoEndpointUris("/connect/userinfo")
                    .SetEndSessionEndpointUris("/connect/logout")
                    .SetIntrospectionEndpointUris("/connect/introspect");

                options.AllowAuthorizationCodeFlow()
                    .AllowClientCredentialsFlow()
                    .AllowRefreshTokenFlow()
                    .AllowPasswordFlow();

                options.RequireProofKeyForCodeExchange();

                options.AddDevelopmentEncryptionCertificate()
                    .AddDevelopmentSigningCertificate();

                options.UseAspNetCore()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableTokenEndpointPassthrough()
                    .EnableUserInfoEndpointPassthrough()
                    .EnableEndSessionEndpointPassthrough();

                // Disable access token encryption in development
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    options.DisableAccessTokenEncryption();
                }
            })
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.UseAspNetCore();
            });

        // Infrastructure Services
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOpenIddictService, OpenIddictService>();

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration)
    {
        // 1. Try Aspire connection (for container orchestration)
        var aspireConnectionString = configuration.GetConnectionString("STEMifyIdentity");
        if (!string.IsNullOrEmpty(aspireConnectionString))
        {
            return aspireConnectionString;
        }

        // 2. Try DefaultConnection (for standalone development)
        var defaultConnectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(defaultConnectionString))
        {
            return defaultConnectionString;
        }

        // 3. Try environment variable (for production)
        var envConnectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING");
        if (!string.IsNullOrEmpty(envConnectionString))
        {
            return envConnectionString;
        }

        throw new InvalidOperationException(
            "No database connection string found. Please configure 'DefaultConnection' in appsettings.json, " +
            "'STEMifyIdentity' for Aspire, or set POSTGRES_CONNECTION_STRING environment variable.");
    }
}