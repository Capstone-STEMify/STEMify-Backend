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
using Sieve.Services;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.Infrastructure;

/// <summary>
/// Infrastructure layer dependency injection configuration
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = GetConnectionString(configuration);
        Console.WriteLine($"Using connection string: {connectionString}");
        // Database Context Configuration
        
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly("Identity.Infrastructure");
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null
                    );

                    // Aspire-specific settings
                    npgsqlOptions.CommandTimeout(30);
                }
            );

            // Enable OpenIddict entities
            options.UseOpenIddict<Guid>();

            // Enable sensitive data logging in development
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });
        services.AddScoped<ApplicationDbContextSeed>();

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
        services
            .AddIdentity<ApplicationUser, ApplicationRole>(options =>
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
        services
            .AddOpenIddict()
            .AddCore(options =>
            {
                options
                    .UseEntityFrameworkCore()
                    .UseDbContext<ApplicationDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            })
            .AddServer(options =>
            {
                options
                    .SetAuthorizationEndpointUris("/connect/authorize")
                    .SetTokenEndpointUris("/connect/token")
                    .SetUserInfoEndpointUris("/connect/userinfo")
                    .SetEndSessionEndpointUris("/connect/logout")
                    .SetIntrospectionEndpointUris("/connect/introspect");

                options
                    .AllowAuthorizationCodeFlow()
                    .AllowClientCredentialsFlow()
                    .AllowRefreshTokenFlow()
                    .AllowPasswordFlow();

                options.RegisterScopes(Scopes.Email, Scopes.Profile, Scopes.Roles);
                options.IgnoreScopePermissions();
                options.RequireProofKeyForCodeExchange();

                options.AddDevelopmentEncryptionCertificate().AddDevelopmentSigningCertificate();

                options
                    .UseAspNetCore()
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

        // Authentication & Authorization
        services
            .AddAuthentication()
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ReturnUrlParameter = "returnUrl";
            });
        services.AddAuthorization();

        // Infrastructure Services
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOpenIddictService, OpenIddictService>();
        services.AddScoped<IAuthorizationProcessingService, AuthorizationProcessingService>();
        services.AddScoped<ITokenExchangeService, TokenExchangeService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();
        services.AddScoped<ITeacherProfileRepository, TeacherProfileRepository>();
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
        services.AddScoped<IOpenIddictConfigurationService, OpenIddictConfigurationService>();

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration)
    {
        // Log all available connection strings for debugging
        var logger = configuration.GetSection("Logging").Get<object>();

        // 1. Try multiple Aspire connection string variations
        var aspireConnectionStrings = new[]
        {
            "sTemifyidentity",
            "stemifyidentity",
            "stemify-identity",
            "identity",
        };

        foreach (var connName in aspireConnectionStrings)
        {
            var connString = configuration.GetConnectionString(connName);
            if (!string.IsNullOrEmpty(connString))
            {
                Console.WriteLine($"Found Aspire connection string: {connName}");
                return connString;
            }
        }

        // 2. Try DefaultConnection (for standalone development)
        var defaultConnectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(defaultConnectionString))
        {
            Console.WriteLine("Using DefaultConnection");
            return defaultConnectionString;
        }

        // 3. Try environment variable (for production)
        var envConnectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING");
        if (!string.IsNullOrEmpty(envConnectionString))
        {
            Console.WriteLine("Using environment variable connection string");
            return envConnectionString;
        }

        // Debug: Log all available connection strings
        var connectionStrings = configuration.GetSection("ConnectionStrings").GetChildren();
        Console.WriteLine("Available connection strings:");
        foreach (var conn in connectionStrings)
        {
            Console.WriteLine($"   - {conn.Key}: {conn.Value}");
        }

        throw new InvalidOperationException(
            "No database connection string found. Please configure 'DefaultConnection' in appsettings.json, "
                + "or ensure Aspire is injecting the connection string properly."
        );
    }
}
