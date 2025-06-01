using Identity.Infrastructor.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Identity.Web.Definitions.Database;

/// <summary>
/// Database definition
/// </summary>
public class DatabaseDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		// 🎯 SMART CONNECTION STRATEGY:
		// 1. Aspire mode: Use injected "STEMifyIdentity" connection (from AddDatabase)
		// 2. Standalone mode: Use "DefaultConnection" from appsettings.json
		// 3. Production: Use environment variables or external configuration

		string connectionString;
		string connectionSource;

		// Check if running in Aspire context (connection string injected by AppHost)
		var aspireConnectionString = builder.Configuration.GetConnectionString("STEMifyIdentity");

		if (!string.IsNullOrEmpty(aspireConnectionString))
		{
			// 🐘 Aspire mode: Use PostgreSQL container managed by AppHost
			connectionString = aspireConnectionString;
			connectionSource = "Aspire Container (STEMifyIdentity)";
		}
		else
		{
			// 🔧 Standalone/Production mode: Use DefaultConnection
			connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
				?? Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
				?? throw new InvalidOperationException(
					"No database connection string found. Please configure 'DefaultConnection' in appsettings.json or set POSTGRES_CONNECTION_STRING environment variable.");

			connectionSource = connectionString.StartsWith("Host=localhost")
				? "Standalone (DefaultConnection)"
				: "Production (Environment/External)";
		}

		// Log connection info (safely)
		var serviceProvider = builder.Services.BuildServiceProvider();
		var logger = serviceProvider.GetService<ILogger<DatabaseDefinition>>();

		logger?.LogInformation("🎯 Database Mode: {ConnectionSource}", connectionSource);
		logger?.LogInformation("🔗 Connection: {MaskedConnection}", MaskConnectionStringPassword(connectionString));

		// Configure DbContext with the resolved connection string
		services.AddDbContext<ApplicationDbContext>(options =>
		{
			options.UseNpgsql(connectionString, npgsqlOptions =>
			{
				npgsqlOptions.MigrationsAssembly(Assembly.GetExecutingAssembly().GetName().Name);
				npgsqlOptions.EnableRetryOnFailure(
					maxRetryCount: 3,
					maxRetryDelay: TimeSpan.FromSeconds(30),
					errorCodesToAdd: null);
			});

			// Enable OpenIddict entities
			options.UseOpenIddict<Guid>();
		});
	}

	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		// Ensure database is created and migrations are applied
		using var scope = app.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseDefinition>>();

		try
		{
			// Force apply migrations in development - essential for Aspire environment
			if (app.Environment.IsDevelopment())
			{
				logger.LogInformation("=== FORCE APPLYING DATABASE MIGRATIONS ===");

				// Wait a bit for PostgreSQL to be fully ready
				Task.Delay(2000).Wait();

				// Check if database can be connected to with retries
				int retryCount = 0;
				bool canConnect = false;
				while (retryCount < 10 && !canConnect)
				{
					canConnect = CanConnectToDatabase(context, logger);
					if (!canConnect)
					{
						retryCount++;
						logger.LogWarning("Database connection attempt {RetryCount}/10 failed. Retrying in 3 seconds...", retryCount);
						Task.Delay(3000).Wait();
					}
				}

				if (!canConnect)
				{
					logger.LogError("Cannot connect to database after 10 attempts. Skipping migrations.");
					return;
				}

				logger.LogInformation("Database connection successful. Applying migrations...");

				// Force apply all pending migrations
				context.Database.Migrate();

				logger.LogInformation("✅ Database migrations applied successfully!");

				// Verify OpenIddict tables exist
				var appliedMigrations = context.Database.GetAppliedMigrations().ToList();
				logger.LogInformation("Applied migrations: {AppliedMigrations}", string.Join(", ", appliedMigrations));
			}
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred while migrating the database: {ErrorMessage}", ex.Message);

			// In development, don't throw to allow app to start without database
			if (app.Environment.IsDevelopment())
			{
				logger.LogWarning("Continuing app startup without database migrations due to error.");
			}
			else
			{
				throw;
			}
		}
	}

	private static bool CanConnectToDatabase(ApplicationDbContext context, ILogger logger)
	{
		try
		{
			logger.LogInformation("Testing database connection...");

			// Try to connect and get a simple query
			var canConnect = context.Database.CanConnect();

			if (canConnect)
			{
				logger.LogInformation("Database connection successful.");
			}
			else
			{
				logger.LogWarning("Database connection failed - CanConnect returned false.");
			}

			return canConnect;
		}
		catch (Exception ex)
		{
			logger.LogWarning(ex, "Database connection failed: {Message}", ex.Message);
			return false;
		}
	}

	private static string MaskConnectionStringPassword(string connectionString)
	{
		if (string.IsNullOrEmpty(connectionString))
			return connectionString;

		return System.Text.RegularExpressions.Regex.Replace(
			connectionString,
			@"Password=([^;]+)",
			"Password=***",
			System.Text.RegularExpressions.RegexOptions.IgnoreCase);
	}

	public override int Order => 1;
}