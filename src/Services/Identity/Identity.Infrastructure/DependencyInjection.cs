using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Interfaces.Services;
using IdentityIEmailService = Identity.Application.Common.Interfaces.Services.IEmailService;
using Identity.Application.Extensions;
using Identity.Application.Services;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Data.Seeders;
using Identity.Infrastructure.Identity;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Sieve.Services;
using static OpenIddict.Abstractions.OpenIddictConstants;
using Microsoft.AspNetCore.Authentication;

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
        // Ensure DbContext is registered before Infrastructure services
        // This is critical for IdentityUnitOfWork dependency injection
        EnsureDbContextRegistered(services, configuration);

        // Register Application layer services
        services.AddApplicationServices();

        // New clean architecture seeding implementation
        services.AddScoped<IRoleSeeder, RoleSeeder>();
        services.AddScoped<IUserSeeder, UserSeeder>();
        services.AddScoped<IOAuthSeeder, OAuthSeeder>();

        // Register all seeding strategies
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IRoleSeeder>()
        );
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IUserSeeder>()
        );
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IOAuthSeeder>()
        );

        // Register the main data seeder service
        services.AddScoped<IDataSeeder, DataSeederService>();

        // Sieve for filtering, sorting, and pagination
        services.AddScoped<ISieveProcessor, SieveProcessor>();

        // Domain Events
        // services.AddScoped<IDomainEventsAccessor, DomainEventsAccessor>();
        // services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

        // Unit of Work & Repository Pattern
        // services.AddScoped<IEfUnitOfWork<ApplicationDbContext>, EfUnitOfWork<ApplicationDbContext>>();
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        // Identity Framework Configuration with TPT ApplicationUser hierarchy
        // This configuration supports Teacher and Student entities through TPT inheritance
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
                options.SetIssuer(
                    new Uri(configuration["OpenIddict:Issuer"] ?? "https://localhost:7131")
                );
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
                    .DisableTransportSecurityRequirement()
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

                options.Cookie.HttpOnly = true;

                options.Cookie.SameSite = SameSiteMode.None;

                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            })
            // Google Authentication Configuration


            .AddGoogle(googleOptions =>
            {
                var googleAuthSection = configuration.GetSection("Authentication:Google");
                googleOptions.ClientId = googleAuthSection["ClientId"] ?? string.Empty;
                googleOptions.ClientSecret = googleAuthSection["ClientSecret"] ?? string.Empty;
                googleOptions.SaveTokens = true;

                // Request additional scopes for user information
                googleOptions.Scope.Add("profile");
                googleOptions.Scope.Add("email");

                // Map claims from Google to ASP.NET Identity claims
                googleOptions.ClaimActions.MapJsonKey("urn:google:picture", "picture", "url");
                googleOptions.ClaimActions.MapJsonKey("urn:google:locale", "locale", "string");
            });
        services.AddAuthorization();

        // Infrastructure Services
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOpenIddictService, OpenIddictService>();
        services.AddScoped<IAuthorizationProcessingService, AuthorizationProcessingService>();
        services.AddScoped<ITokenExchangeService, TokenExchangeService>();

        // External Authentication Services
        services.AddScoped<IExternalAuthenticationService, GoogleAuthenticationService>();
        // Configure shared email service with mapped configuration
        // Configure email settings using strongly-typed configuration
        services.Configure<global::Infrastructure.Configurations.SMTPEmailSetting>(configuration.GetSection("EmailSettings"));

        var check = configuration.GetSection("EmailSettings");

        // Register shared email services with concrete implementation
        services.AddSingleton<Contracts.Configurations.IEmailSettings>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<global::Infrastructure.Configurations.SMTPEmailSetting>>().Value;
            return settings; // SMTPEmailSetting implements IEmailSettings
        });
        
        // Fix: Register IOptions<IEmailSettings> for shared EmailService constructor
        services.AddSingleton<IOptions<Contracts.Configurations.IEmailSettings>>(provider =>
        {
            var concreteSettings = provider.GetRequiredService<IOptions<global::Infrastructure.Configurations.SMTPEmailSetting>>();
            return Options.Create<Contracts.Configurations.IEmailSettings>(concreteSettings.Value);
        });
        
        services.AddSingleton<Contracts.Abstractions.Services.IEmailTemplateService, global::Infrastructure.Services.EmailTemplateService>();
        services.AddScoped<Contracts.Abstractions.Services.IEmailService, global::Infrastructure.Services.EmailService>();
        
        // Register Identity-specific email service adapter
        services.AddScoped<IdentityIEmailService, IdentityEmailServiceAdapter>();
        // Repository Pattern - Clean Architecture with TPT support
        // Application repository interfaces (Clean Architecture principle)
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITeacherRepository, TeacherRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IJobRoleRepository, JobRoleRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();

        // Base repository implementation is now handled through inheritance

        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
        services.AddScoped<IOpenIddictConfigurationService, OpenIddictConfigurationService>();

        return services;
    }

    /// <summary>
    /// Ensure ApplicationDbContext is registered in DI container
    /// This method handles both standalone and Aspire scenarios
    /// </summary>
    private static void EnsureDbContextRegistered(
        IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Check if DbContext is already registered (from Aspire or manual configuration)
        var dbContextDescriptor = services.FirstOrDefault(x =>
            x.ServiceType == typeof(ApplicationDbContext)
        );
        var dbContextOptionsDescriptor = services.FirstOrDefault(x =>
            x.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
        );

        // If DbContext is not registered, register it manually (for standalone mode)
        if (dbContextDescriptor == null && dbContextOptionsDescriptor == null)
        {
            var connectionString =
                configuration.GetConnectionString("stemifyidentity")
    ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No database connection string found. Please configure 'DefaultConnection' or 'stemifyidentity' connectionstring."
                );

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
                    }
                );

                options.UseOpenIddict<Guid>();

                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });
        }
    }
}
