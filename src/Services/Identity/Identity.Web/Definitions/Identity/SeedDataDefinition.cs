using Identity.Infrastructor.Identity;
using Identity.Web.Services;
using Microsoft.AspNetCore.Identity;

namespace Identity.Web.Definitions.Identity;

/// <summary>
/// Seed data definition - Simplified and Clean Architecture compliant
/// </summary>
public class SeedDataDefinition : Definition
{
	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		if (!app.Environment.IsDevelopment())
		{
			return; // Only seed in development
		}

		using var scope = app.Services.CreateScope();
		var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedDataDefinition>>();

		try
		{
			logger.LogInformation("🌱 Starting data seeding process...");

			var databaseHealthService = scope.ServiceProvider.GetRequiredService<IDatabaseHealthService>();
			var openIddictService = scope.ServiceProvider.GetRequiredService<IOpenIddictConfigurationService>();
			var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

			// Wait for database to be ready
			if (!databaseHealthService.WaitForDatabaseReadyAsync().GetAwaiter().GetResult())
			{
				logger.LogError("❌ Database not ready. Skipping data seeding.");
				return;
			}

			// Seed OpenIddict data
			SeedOpenIddictDataAsync(openIddictService, logger).GetAwaiter().GetResult();

			// Seed users
			SeedUsersAsync(userManager, logger).GetAwaiter().GetResult();

			logger.LogInformation("✅ Data seeding completed successfully!");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred during data seeding: {ErrorMessage}", ex.Message);

			if (!app.Environment.IsDevelopment())
			{
				throw;
			}

			logger.LogWarning("Continuing app startup without data seeding due to error.");
		}
	}

	private static async Task SeedOpenIddictDataAsync(IOpenIddictConfigurationService service, ILogger logger)
	{
		logger.LogInformation("🌱 Seeding OAuth scopes and applications...");

		if (!await service.EnsureScopesExistAsync())
		{
			throw new InvalidOperationException("Failed to create OpenIddict scopes");
		}

		if (!await service.EnsureApplicationsExistAsync())
		{
			throw new InvalidOperationException("Failed to create OpenIddict applications");
		}

		logger.LogInformation("✅ OpenIddict data seeded successfully!");
	}

	private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, ILogger logger)
	{
		logger.LogInformation("🌱 Seeding users...");

		var usersToCreate = new[]
		{
			new { Email = "admin@stemify.com", Password = "Admin123!", Role = "Administrator" },
			new { Email = "teacher@stemify.com", Password = "Teacher123!", Role = "Teacher" },
			new { Email = "student@stemify.com", Password = "Student123!", Role = "Student" }
		};

		foreach (var userData in usersToCreate)
		{
			await CreateUserIfNotExistsAsync(userManager, userData.Email, userData.Password, userData.Role, logger);
		}

		logger.LogInformation("✅ Users seeded successfully!");
	}

	private static async Task CreateUserIfNotExistsAsync(
		UserManager<ApplicationUser> userManager,
		string email,
		string password,
		string role,
		ILogger logger)
	{
		if (await userManager.FindByEmailAsync(email) != null)
		{
			return; // User already exists
		}

		var user = new ApplicationUser
		{
			UserName = email,
			Email = email,
			EmailConfirmed = true
		};

		var result = await userManager.CreateAsync(user, password);
		if (result.Succeeded)
		{
			await userManager.AddToRoleAsync(user, role);
			logger.LogInformation("Created user: {Email} with role: {Role}", email, role);
		}
		else
		{
			logger.LogWarning("Failed to create user {Email}: {Errors}",
				email, string.Join(", ", result.Errors.Select(e => e.Description)));
		}
	}

	public override int Order => 200; // Should run after DatabaseDefinition (Order = 1)
}