using Identity.Application.Common.Interfaces;

namespace Identity.Web.Definitions.Identity;

/// <summary>
/// Seed data definition - Clean Architecture compliant startup orchestration
/// This layer only handles startup orchestration, business logic is in lower layers
/// </summary>
public class SeedDataDefinition : Definition
{
	/// <summary>
	/// Configure application - Only orchestrates seeding, doesn't contain business logic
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
			logger.LogInformation("🌱 Starting application data seeding...");

			// Use application service for seeding (Clean Architecture compliance)
			var seedDataService = scope.ServiceProvider.GetRequiredService<ISeedDataService>();

			var result = seedDataService.SeedAllDataAsync().GetAwaiter().GetResult();

			if (result.Success)
			{
				logger.LogInformation("✅ {Message} (Duration: {Duration})",
					result.Message, result.Duration);

				// Log details if available
				if (result.Details.Any())
				{
					foreach (var detail in result.Details)
					{
						logger.LogDebug("📊 {Key}: {@Value}", detail.Key, detail.Value);
					}
				}
			}
			else
			{
				logger.LogError("❌ {Message}", result.Message);

				if (result.Exception != null)
				{
					logger.LogError(result.Exception, "Seeding failed with exception");
				}

				if (!app.Environment.IsDevelopment())
				{
					throw new InvalidOperationException($"Seeding failed: {result.Message}", result.Exception);
				}

				logger.LogWarning("Continuing app startup without data seeding due to error (Development mode).");
			}
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred during startup seeding orchestration");

			if (!app.Environment.IsDevelopment())
			{
				throw;
			}

			logger.LogWarning("Continuing app startup without data seeding due to error (Development mode).");
		}
	}

	public override int Order => 200; // Should run after DatabaseDefinition (Order = 1)
}