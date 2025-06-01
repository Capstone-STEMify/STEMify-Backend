using Identity.Infrastructor.Identity;
using Identity.Infrastructor.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.Web.Definitions.Identity;

/// <summary>
/// Seed data definition
/// </summary>
public class SeedDataDefinition : Definition
{
	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		using var scope = app.Services.CreateScope();
		var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedDataDefinition>>();

		try
		{
			// Only seed in development environment and wait for database to be ready
			if (!app.Environment.IsDevelopment())
			{
				logger.LogInformation("Skipping data seeding in non-development environment.");
				return;
			}

			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

			logger.LogInformation("🌱 Starting data seeding process...");

			// Wait for database to be ready with retries
			int retryCount = 0;
			bool isDatabaseReady = false;

			while (retryCount < 20 && !isDatabaseReady)
			{
				retryCount++;
				logger.LogInformation("Database readiness check attempt {RetryCount}/20...", retryCount);

				try
				{
					if (!context.Database.CanConnect())
					{
						logger.LogWarning("Database connection not available. Retrying in 2 seconds...");
						Task.Delay(2000).Wait();
						continue;
					}

					// Check if essential tables exist
					if (!DoesTableExist(context, "OpenIddictApplications"))
					{
						logger.LogWarning("OpenIddict tables not found. Waiting for migrations... Retrying in 2 seconds...");
						Task.Delay(2000).Wait();
						continue;
					}

					// All checks passed
					isDatabaseReady = true;
					logger.LogInformation("✅ Database is ready for seeding!");
				}
				catch (Exception ex)
				{
					logger.LogWarning(ex, "Database readiness check failed: {Message}. Retrying...", ex.Message);
					Task.Delay(2000).Wait();
				}
			}

			if (!isDatabaseReady)
			{
				logger.LogError("❌ Database not ready after 20 attempts. Skipping data seeding.");
				return;
			}

			var applicationManager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
			var scopeManager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
			var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

			logger.LogInformation("🌱 Seeding OAuth scopes and applications...");
			SeedApplicationsAndScopes(applicationManager, scopeManager).GetAwaiter().GetResult();

			logger.LogInformation("🌱 Seeding roles...");
			SeedRoles(roleManager).GetAwaiter().GetResult();

			logger.LogInformation("🌱 Seeding users...");
			SeedUsers(userManager).GetAwaiter().GetResult();

			logger.LogInformation("✅ Data seeding completed successfully!");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred during data seeding: {ErrorMessage}", ex.Message);

			// Don't throw in development to allow app to start
			if (app.Environment.IsDevelopment())
			{
				logger.LogWarning("Continuing app startup without data seeding due to error.");
			}
			else
			{
				throw;
			}
		}
	}

	private static bool DoesTableExist(ApplicationDbContext context, string tableName)
	{
		try
		{
			// Try to query the table directly - if it doesn't exist, an exception will be thrown
			var sql = $"SELECT 1 FROM \"{tableName}\" LIMIT 1";
			var result = context.Database.ExecuteSqlRaw("SELECT 1 FROM information_schema.tables WHERE table_name = {0} LIMIT 1", tableName);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static async Task SeedApplicationsAndScopes(IOpenIddictApplicationManager applicationManager, IOpenIddictScopeManager scopeManager)
	{
		// Create scopes
		if (await scopeManager.FindByNameAsync("api") == null)
		{
			await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
			{
				Name = "api",
				DisplayName = "API Access",
				Description = "Access to the API",
				Resources = { "stemify-api" }
			});
		}

		// Create Swagger UI client - Force recreate to update redirect_uri
		const string swaggerClientId = "swagger-ui";
		var existingSwaggerClient = await applicationManager.FindByClientIdAsync(swaggerClientId);
		if (existingSwaggerClient != null)
		{
			await applicationManager.DeleteAsync(existingSwaggerClient);
		}
		{
			await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
			{
				ClientId = swaggerClientId,
				DisplayName = "Swagger UI",
				ConsentType = ConsentTypes.Implicit,
				ClientType = ClientTypes.Public,
				RedirectUris =
				{
					new Uri("https://localhost:7131/swagger/oauth2-redirect.html"),
					new Uri("http://localhost:7131/swagger/oauth2-redirect.html")
				},
				Permissions =
				{
					Permissions.Endpoints.Authorization,
					Permissions.Endpoints.Token,
					Permissions.GrantTypes.AuthorizationCode,
					Permissions.ResponseTypes.Code,
					Permissions.Scopes.Email,
					Permissions.Scopes.Profile,
					Permissions.Scopes.Roles,
					Permissions.Prefixes.Scope + "api"
				},
				Requirements =
				{
					Requirements.Features.ProofKeyForCodeExchange
				}
			});
		}

		// Create API client for server-to-server communication
		const string apiClientId = "stemify-api-client";
		if (await applicationManager.FindByClientIdAsync(apiClientId) == null)
		{
			await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
			{
				ClientId = apiClientId,
				ClientSecret = "stemify-api-secret-key-2024",
				DisplayName = "STEMify API Client",
				ConsentType = ConsentTypes.Implicit,
				ClientType = ClientTypes.Confidential,
				Permissions =
				{
					Permissions.Endpoints.Token,
					Permissions.GrantTypes.ClientCredentials,
					Permissions.Prefixes.Scope + "api"
				}
			});
		}

		// Create web client
		const string webClientId = "stemify-web-client";
		if (await applicationManager.FindByClientIdAsync(webClientId) == null)
		{
			await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
			{
				ClientId = webClientId,
				DisplayName = "STEMify Web Client",
				ConsentType = ConsentTypes.Explicit,
				ClientType = ClientTypes.Public,
				RedirectUris =
				{
					new Uri("https://localhost:7000/authentication/login-callback"),
					new Uri("http://localhost:7000/authentication/login-callback")
				},
				PostLogoutRedirectUris =
				{
					new Uri("https://localhost:7000/authentication/logout-callback"),
					new Uri("http://localhost:7000/authentication/logout-callback")
				},
				Permissions =
				{
					Permissions.Endpoints.Authorization,
					Permissions.Endpoints.Token,
					Permissions.Endpoints.EndSession,
					Permissions.GrantTypes.AuthorizationCode,
					Permissions.GrantTypes.RefreshToken,
					Permissions.ResponseTypes.Code,
					Permissions.Scopes.Email,
					Permissions.Scopes.Profile,
					Permissions.Scopes.Roles,
					Permissions.Prefixes.Scope + "api"
				},
				Requirements =
				{
					Requirements.Features.ProofKeyForCodeExchange
				}
			});
		}
	}

	private static async Task SeedRoles(RoleManager<ApplicationRole> roleManager)
	{
		// Create Administrator role
		if (!await roleManager.RoleExistsAsync("Administrator"))
		{
			var adminRole = new ApplicationRole
			{
				Name = "Administrator",
				NormalizedName = "ADMINISTRATOR"
			};
			await roleManager.CreateAsync(adminRole);
		}

		// Create Teacher role
		if (!await roleManager.RoleExistsAsync("Teacher"))
		{
			var teacherRole = new ApplicationRole
			{
				Name = "Teacher",
				NormalizedName = "TEACHER"
			};
			await roleManager.CreateAsync(teacherRole);
		}

		// Create Student role
		if (!await roleManager.RoleExistsAsync("Student"))
		{
			var studentRole = new ApplicationRole
			{
				Name = "Student",
				NormalizedName = "STUDENT"
			};
			await roleManager.CreateAsync(studentRole);
		}
	}

	private static async Task SeedUsers(UserManager<ApplicationUser> userManager)
	{
		// Create admin user
		const string adminEmail = "admin@stemify.com";
		if (await userManager.FindByEmailAsync(adminEmail) == null)
		{
			var adminUser = new ApplicationUser
			{
				UserName = adminEmail,
				Email = adminEmail,
				EmailConfirmed = true
			};

			var result = await userManager.CreateAsync(adminUser, "Admin123!");
			if (result.Succeeded)
			{
				await userManager.AddToRoleAsync(adminUser, "Administrator");
			}
		}

		// Create test teacher
		const string teacherEmail = "teacher@stemify.com";
		if (await userManager.FindByEmailAsync(teacherEmail) == null)
		{
			var teacherUser = new ApplicationUser
			{
				UserName = teacherEmail,
				Email = teacherEmail,
				EmailConfirmed = true
			};

			var result = await userManager.CreateAsync(teacherUser, "Teacher123!");
			if (result.Succeeded)
			{
				await userManager.AddToRoleAsync(teacherUser, "Teacher");
			}
		}

		// Create test student
		const string studentEmail = "student@stemify.com";
		if (await userManager.FindByEmailAsync(studentEmail) == null)
		{
			var studentUser = new ApplicationUser
			{
				UserName = studentEmail,
				Email = studentEmail,
				EmailConfirmed = true
			};

			var result = await userManager.CreateAsync(studentUser, "Student123!");
			if (result.Succeeded)
			{
				await userManager.AddToRoleAsync(studentUser, "Student");
			}
		}
	}

	public override int Order => 200; // Should run after DatabaseDefinition (Order = 1)
}