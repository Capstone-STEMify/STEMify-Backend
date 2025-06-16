using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Identity;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.UseOpenIddict<Guid>();
        });

        // Identity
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

        // OpenIddict
        services.AddOpenIddict()
            .AddCore(options =>
            {
                options.UseEntityFrameworkCore()
                    .UseDbContext<ApplicationDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            })
            .AddServer(options =>
            {
                // Set the authorization endpoint
                options.SetAuthorizationEndpointUris("/connect/authorize")
                    .SetTokenEndpointUris("/connect/token")
                    .SetUserInfoEndpointUris("/connect/userinfo")
                    .SetEndSessionEndpointUris("/connect/logout")
                    .SetIntrospectionEndpointUris("/connect/introspect");

                // Enable authorization code flow
                options.AllowAuthorizationCodeFlow()
                    .AllowClientCredentialsFlow()
                    .AllowRefreshTokenFlow()
                    .AllowPasswordFlow();

                // Enable PKCE
                options.RequireProofKeyForCodeExchange();

                // Development certificates (replace with production certificates)
                // if (Environment.IsDevelopment())
                // {
                options.AddDevelopmentEncryptionCertificate()
                    .AddDevelopmentSigningCertificate();
                // }
                // else
                // {
                // TODO: Configure production certificates
                // options.AddEncryptionCertificate(...)
                // options.AddSigningCertificate(...)
                //}

                // ASP.NET Core integration
                options.UseAspNetCore()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableTokenEndpointPassthrough()
                    .EnableUserInfoEndpointPassthrough()
                    .EnableEndSessionEndpointPassthrough();

                // Consider enabling access token encryption for production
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

        // Repository Pattern & Unit of Work
        // Repositories - Scoped lifecycle for proper EF Core context handling
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();
        services.AddScoped<ITeacherProfileRepository, TeacherProfileRepository>();

        // Unit of Work - Uses DI for repositories (no manual instantiation)
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        // Infrastructure Services (Adapters)
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOpenIddictService, OpenIddictService>();

        // Clean Architecture Services
        services.AddScoped<ISeedDataService, SeedDataService>();
        services.AddScoped<IOpenIddictConfigurationService, OpenIddictConfigurationService>();
        services.AddScoped<IDatabaseHealthService, DatabaseHealthService>();

        // Database Seeding - Following Classroom service pattern
        services.AddScoped<ApplicationDbContextSeed>();

        return services;
    }
}