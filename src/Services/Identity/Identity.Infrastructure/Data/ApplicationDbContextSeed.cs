using Identity.Application.Common.Interfaces;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;

namespace Identity.Infrastructure.Data;

/// <summary>
/// Database seeding following Classroom service pattern
/// </summary>
public class ApplicationDbContextSeed
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger _logger;

    public ApplicationDbContextSeed(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IServiceProvider serviceProvider,
        ILogger<ApplicationDbContextSeed> logger
    )
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            _logger.LogInformation("Starting database seeding...");

            // Seed Roles
            await SeedRolesAsync();

            // Seed Default Users
            await SeedUsersAsync();

            // Seed OpenIddict Applications
            await SeedOpenIddictApplicationsAsync();

            // Seed OpenIddict Scopes
            await SeedOpenIddictScopesAsync();

            // Seed Sample Data (if in Development)
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (environment == "Development")
            {
                await SeedSampleDataAsync();
            }

            _logger.LogInformation("Database seeding completed successfully!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task SeedRolesAsync()
    {
        _logger.LogInformation("Seeding roles...");

        var roles = new[] { "Student", "Teacher", "Staff", "Admin" };

        foreach (var roleName in roles)
        {
            // Add retry logic for role existence check
            bool roleExists = false;
            int retryCount = 0;
            while (retryCount < 5)
            {
                try
                {
                    roleExists = await _roleManager.RoleExistsAsync(roleName);
                    break; // Success, exit retry loop
                }
                catch (Exception ex)
                {
                    retryCount++;
                    _logger.LogWarning("Role existence check attempt {RetryCount}/5 failed for {RoleName}: {Message}", retryCount, roleName, ex.Message);
                    if (retryCount < 5)
                    {
                        await Task.Delay(1000); // Wait 1 second before retry
                    }
                    else
                    {
                        _logger.LogError("Failed to check role existence for {RoleName} after 5 attempts", roleName);
                        throw; // Re-throw after max retries
                    }
                }
            }

            if (!roleExists)
            {
                var role = new ApplicationRole
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpper(),
                };

                var result = await _roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    _logger.LogInformation("✅ Created role: {RoleName}", roleName);
                }
                else
                {
                    _logger.LogError(
                        "Failed to create role {RoleName}: {Errors}",
                        roleName,
                        string.Join(", ", result.Errors.Select(e => e.Description))
                    );
                }
            }
            else
            {
                _logger.LogInformation("Role {RoleName} already exists, skipping", roleName);
            }
        }
    }

    private async Task SeedUsersAsync()
    {
        _logger.LogInformation("Seeding default users...");

        // Create Administrator
        var adminEmail = "admin@stemify.edu.vn";

        // Add retry logic for user existence check
        ApplicationUser existingAdmin = null;
        int retryCount = 0;
        while (retryCount < 5)
        {
            try
            {
                existingAdmin = await _userManager.FindByEmailAsync(adminEmail);
                break; // Success, exit retry loop
            }
            catch (Exception ex)
            {
                retryCount++;
                _logger.LogWarning("User existence check attempt {RetryCount}/5 failed for {Email}: {Message}", retryCount, adminEmail, ex.Message);
                if (retryCount < 5)
                {
                    await Task.Delay(1000); // Wait 1 second before retry
                }
                else
                {
                    _logger.LogError("Failed to check user existence for {Email} after 5 attempts", adminEmail);
                    throw; // Re-throw after max retries
                }
            }
        }

        if (existingAdmin == null)
        {
            var adminUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                PhoneNumber = "0123456789",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
                EmailConfirmedAt = DateTime.UtcNow,
            };

            var result = await _userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "Admin");
                _logger.LogInformation("Created administrator user: {Email}", adminEmail);
            }
            else
            {
                _logger.LogError(
                    "Failed to create admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );
            }
        }

        // Create Test Teacher
        var teacherEmail = "teacher@stemify.edu.vn";

        // Add retry logic for teacher user existence check
        ApplicationUser existingTeacher = null;
        retryCount = 0;
        while (retryCount < 5)
        {
            try
            {
                existingTeacher = await _userManager.FindByEmailAsync(teacherEmail);
                break; // Success, exit retry loop
            }
            catch (Exception ex)
            {
                retryCount++;
                _logger.LogWarning("User existence check attempt {RetryCount}/5 failed for {Email}: {Message}", retryCount, teacherEmail, ex.Message);
                if (retryCount < 5)
                {
                    await Task.Delay(1000); // Wait 1 second before retry
                }
                else
                {
                    _logger.LogError("Failed to check user existence for {Email} after 5 attempts", teacherEmail);
                    throw; // Re-throw after max retries
                }
            }
        }

        if (existingTeacher == null)
        {
            var teacherUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = teacherEmail,
                Email = teacherEmail,
                EmailConfirmed = true,
                PhoneNumber = "0987654321",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
                EmailConfirmedAt = DateTime.UtcNow,
            };

            var result = await _userManager.CreateAsync(teacherUser, "Teacher123!");
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(teacherUser, "Teacher");
                _logger.LogInformation("Created teacher user: {Email}", teacherEmail);
            }
        }

        // Create Test Student
        var studentEmail = "student@stemify.edu.vn";

        // Add retry logic for student user existence check
        ApplicationUser existingStudent = null;
        retryCount = 0;
        while (retryCount < 5)
        {
            try
            {
                existingStudent = await _userManager.FindByEmailAsync(studentEmail);
                break; // Success, exit retry loop
            }
            catch (Exception ex)
            {
                retryCount++;
                _logger.LogWarning("User existence check attempt {RetryCount}/5 failed for {Email}: {Message}", retryCount, studentEmail, ex.Message);
                if (retryCount < 5)
                {
                    await Task.Delay(1000); // Wait 1 second before retry
                }
                else
                {
                    _logger.LogError("Failed to check user existence for {Email} after 5 attempts", studentEmail);
                    throw; // Re-throw after max retries
                }
            }
        }

        if (existingStudent == null)
        {
            var studentUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = studentEmail,
                Email = studentEmail,
                EmailConfirmed = true,
                PhoneNumber = "0123987654",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
                EmailConfirmedAt = DateTime.UtcNow,
            };

            var result = await _userManager.CreateAsync(studentUser, "Student123!");
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(studentUser, "Student");
                _logger.LogInformation("Created student user: {Email}", studentEmail);
            }
        }
    }

    private async Task SeedOpenIddictApplicationsAsync()
    {
        _logger.LogInformation("Seeding OpenIddict applications...");

        // Use the proper OpenIddictConfigurationService instead of duplicating configuration
        var configService = _serviceProvider.GetRequiredService<IOpenIddictConfigurationService>();

        try
        {
            // Ensure scopes exist first
            var scopesCreated = await configService.EnsureScopesExistAsync();
            if (scopesCreated)
            {
                _logger.LogInformation("✅ OpenIddict scopes configured successfully");
            }
            else
            {
                _logger.LogWarning("⚠️ Failed to configure OpenIddict scopes");
            }

            // Ensure applications exist
            var appsCreated = await configService.EnsureApplicationsExistAsync();
            if (appsCreated)
            {
                _logger.LogInformation("✅ OpenIddict applications configured successfully");
            }
            else
            {
                _logger.LogWarning("⚠️ Failed to configure OpenIddict applications");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to seed OpenIddict applications: {Message}", ex.Message);
            throw;
        }
    }

    private async Task SeedOpenIddictScopesAsync()
    {
        _logger.LogInformation("Seeding OpenIddict scopes...");

        var scopeManager = _serviceProvider.GetRequiredService<IOpenIddictScopeManager>();

        // Enterprise-standard scopes
        var scopes = new[]
        {
            // Standard OIDC scopes
            new
            {
                Name = "openid",
                DisplayName = "OpenID Connect",
                Resources = new string[0],
            },
            new
            {
                Name = "profile",
                DisplayName = "User Profile",
                Resources = new string[0],
            },
            new
            {
                Name = "email",
                DisplayName = "Email Address",
                Resources = new string[0],
            },
            new
            {
                Name = "roles",
                DisplayName = "User Roles",
                Resources = new string[0],
            },
            new
            {
                Name = "offline_access",
                DisplayName = "Offline Access",
                Resources = new string[0],
            },
            // Custom API scopes for STEMify
            new
            {
                Name = "stemify_api",
                DisplayName = "STEMify API Access",
                Resources = new[] { "stemify-web", "stemify-mobile" },
            },
            new
            {
                Name = "classroom_api",
                DisplayName = "Classroom API Access",
                Resources = new[] { "stemify-web", "stemify-mobile" },
            },
            new
            {
                Name = "resource_api",
                DisplayName = "Resource API Access",
                Resources = new[] { "stemify-web", "stemify-mobile" },
            },
        };

        foreach (var scope in scopes)
        {
            if (await scopeManager.FindByNameAsync(scope.Name) == null)
            {
                var descriptor = new OpenIddictScopeDescriptor
                {
                    Name = scope.Name,
                    DisplayName = scope.DisplayName,
                };

                foreach (var resource in scope.Resources)
                {
                    descriptor.Resources.Add(resource);
                }

                await scopeManager.CreateAsync(descriptor);
                _logger.LogInformation("✅ Created scope: {ScopeName}", scope.Name);
            }
        }
    }

    private async Task SeedSampleDataAsync()
    {
        _logger.LogInformation("Seeding sample data for development...");

        // Add more sample users, profiles, etc. for development
        // This is where you can add test data for development environment

        await _context.SaveChangesAsync();
        _logger.LogInformation("Sample data seeded successfully!");
    }
}
