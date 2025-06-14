using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;

namespace Identity.Infrastructure.Data;

/// <summary>
/// Database seeding following Jason Taylor Clean Architecture pattern
/// </summary>
public static class ApplicationDbContextSeed
{
    public static async Task SeedDefaultDataAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IServiceProvider serviceProvider,
        ILogger logger)
    {
        try
        {
            logger.LogInformation("🌱 Starting database seeding...");

            // Seed Roles
            await SeedRolesAsync(roleManager, logger);

            // Seed Default Users
            await SeedUsersAsync(userManager, logger);

            // Seed OpenIddict Applications
            await SeedOpenIddictApplicationsAsync(serviceProvider, logger);

            // Seed Sample Data (if in Development)
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (environment == "Development")
            {
                await SeedSampleDataAsync(context, userManager, logger);
            }

            logger.LogInformation("✅ Database seeding completed successfully!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ An error occurred while seeding the database");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager, ILogger logger)
    {
        logger.LogInformation("🔐 Seeding roles...");

        var roles = new[]
        {
            "Student",
            "Teacher",
            "Staff",
            "Admin"
        };

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var role = new ApplicationRole
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpper()
                };

                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    logger.LogInformation("✅ Created role: {RoleName}", roleName);
                }
                else
                {
                    logger.LogError("❌ Failed to create role {RoleName}: {Errors}",
                        roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, ILogger logger)
    {
        logger.LogInformation("👤 Seeding default users...");

        // Create Administrator
        var adminEmail = "admin@stemify.edu.vn";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                PhoneNumber = "0123456789"
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("✅ Created administrator user: {Email}", adminEmail);
            }
            else
            {
                logger.LogError("❌ Failed to create admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // Create Test Teacher
        var teacherEmail = "teacher@stemify.edu.vn";
        if (await userManager.FindByEmailAsync(teacherEmail) == null)
        {
            var teacherUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = teacherEmail,
                Email = teacherEmail,
                EmailConfirmed = true,
                PhoneNumber = "0987654321"
            };

            var result = await userManager.CreateAsync(teacherUser, "Teacher123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(teacherUser, "Teacher");
                logger.LogInformation("✅ Created teacher user: {Email}", teacherEmail);
            }
        }

        // Create Test Student
        var studentEmail = "student@stemify.edu.vn";
        if (await userManager.FindByEmailAsync(studentEmail) == null)
        {
            var studentUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = studentEmail,
                Email = studentEmail,
                EmailConfirmed = true,
                PhoneNumber = "0123987654"
            };

            var result = await userManager.CreateAsync(studentUser, "Student123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(studentUser, "Student");
                logger.LogInformation("✅ Created student user: {Email}", studentEmail);
            }
        }
    }

    private static async Task SeedOpenIddictApplicationsAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        logger.LogInformation("🔑 Seeding OpenIddict applications...");

        var applicationManager = serviceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        // STEMify Web Application
        if (await applicationManager.FindByClientIdAsync("stemify-web") == null)
        {
            await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "stemify-web",
                ClientSecret = "stemify-web-secret",
                ConsentType = OpenIddictConstants.ConsentTypes.Explicit,
                DisplayName = "STEMify Web Application",
                ClientType = OpenIddictConstants.ClientTypes.Confidential,
                PostLogoutRedirectUris =
                {
                    new Uri("https://localhost:7001/signout-callback-oidc"),
                    new Uri("https://localhost:7001/")
                },
                RedirectUris =
                {
                    new Uri("https://localhost:7001/signin-oidc")
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
                },
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.EndSession,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Roles
                }
            });

            logger.LogInformation("✅ Created OpenIddict application: stemify-web");
        }

        // STEMify Mobile Application
        if (await applicationManager.FindByClientIdAsync("stemify-mobile") == null)
        {
            await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "stemify-mobile",
                ConsentType = OpenIddictConstants.ConsentTypes.Systematic,
                DisplayName = "STEMify Mobile Application",
                ClientType = OpenIddictConstants.ClientTypes.Public,
                RedirectUris =
                {
                    new Uri("com.stemify.mobile://callback")
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
                },
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Roles
                }
            });

            logger.LogInformation("✅ Created OpenIddict application: stemify-mobile");
        }
    }

    private static async Task SeedSampleDataAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        ILogger logger)
    {
        logger.LogInformation("🧪 Seeding sample data for development...");

        // Add more sample users, profiles, etc. for development
        // This is where you can add test data for development environment

        await context.SaveChangesAsync();
        logger.LogInformation("✅ Sample data seeded successfully!");
    }
}