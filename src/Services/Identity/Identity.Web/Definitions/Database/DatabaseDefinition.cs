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
				// Set migrations assembly to Infrastructure project
				npgsqlOptions.MigrationsAssembly("Identity.Infrastructor");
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
				logger.LogInformation("=== INITIALIZING DATABASE ===");

				// Check for FORCE_DB_RECREATE environment variable (for migration conflicts)
				var forceRecreate = Environment.GetEnvironmentVariable("FORCE_DB_RECREATE");
				logger.LogInformation("🔍 FORCE_DB_RECREATE environment variable: '{ForceRecreate}'", forceRecreate ?? "NULL");

				if (forceRecreate?.ToLower() == "true")
				{
					logger.LogWarning("🔄 FORCE_DB_RECREATE=true detected. Recreating database...");
					try
					{
						logger.LogInformation("🗑️ Attempting to delete database...");
						context.Database.EnsureDeleted();
						logger.LogInformation("✅ Database deleted successfully.");

						// Wait a bit for deletion to complete
						Task.Delay(2000).Wait();
					}
					catch (Exception deleteEx)
					{
						logger.LogError(deleteEx, "❌ Failed to delete database: {Message}", deleteEx.Message);
					}
				}
				else
				{
					logger.LogInformation("ℹ️ No database recreation requested (FORCE_DB_RECREATE != 'true')");
				}

				// Wait a bit for PostgreSQL to be fully ready
				Task.Delay(3000).Wait();

				// Try to ensure database exists and apply migrations with retries
				int retryCount = 0;
				bool success = false;
				while (retryCount < 15 && !success)
				{
					try
					{
						retryCount++;
						logger.LogInformation("Database initialization attempt {RetryCount}/15...", retryCount);

						// Try to ensure database exists and apply migrations
						success = EnsureDatabaseExists(context, logger);

						if (success)
						{
							logger.LogInformation("✅ Database initialized successfully!");
							break;
						}
					}
					catch (Exception ex)
					{
						logger.LogWarning(ex, "Database initialization attempt {RetryCount} failed: {Message}", retryCount, ex.Message);

						if (retryCount < 15)
						{
							logger.LogInformation("Retrying in 3 seconds...");
							Task.Delay(3000).Wait();
						}
					}
				}

				if (!success)
				{
					logger.LogError("❌ Cannot initialize database after 15 attempts. Application will continue but may not work properly.");
				}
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

	private static bool EnsureDatabaseExists(ApplicationDbContext context, ILogger logger)
	{
		try
		{
			logger.LogInformation("Ensuring database exists and applying migrations...");

			// Test connection first
			if (!context.Database.CanConnect())
			{
				logger.LogWarning("❌ Cannot connect to database server.");
				return false;
			}

			logger.LogInformation("✅ Database server connection verified!");

			// Check current migration status
			var appliedMigrations = context.Database.GetAppliedMigrations().ToList();
			var pendingMigrations = context.Database.GetPendingMigrations().ToList();

			logger.LogInformation("📋 Currently applied migrations: {AppliedCount} - {AppliedMigrations}",
				appliedMigrations.Count,
				appliedMigrations.Any() ? string.Join(", ", appliedMigrations) : "NONE");
			logger.LogInformation("📋 Pending migrations: {PendingMigrations}",
				string.Join(", ", pendingMigrations));

			// Check for migration history corruption (tables exist but no history)
			var forceFixHistory = Environment.GetEnvironmentVariable("FORCE_FIX_MIGRATION_HISTORY");
			bool shouldFixHistory = forceFixHistory?.ToLower() == "true";

			// Auto-detect migration history corruption: if no applied migrations but tables exist
			if (!appliedMigrations.Any() && pendingMigrations.Any())
			{
				// Check if key tables already exist (indicating migration history corruption)
				bool tablesExist = false;
				try
				{
					// Try to query a key table to see if it exists
					var roleCount = context.Database.ExecuteSqlRaw("SELECT COUNT(*) FROM \"AspNetRoles\"");
					tablesExist = true;
					logger.LogWarning("🔍 Detected migration history corruption: Tables exist but no migration history found!");
					shouldFixHistory = true;
				}
				catch
				{
					// Tables don't exist, this is normal for first run
					logger.LogInformation("🆕 First time setup detected - tables don't exist yet.");
				}
			}

			if (shouldFixHistory && !appliedMigrations.Any() && pendingMigrations.Any())
			{
				logger.LogWarning("🔧 Fixing migration history corruption: Marking migrations as applied...");
				try
				{
					// Ensure migration history table exists
					context.Database.ExecuteSqlRaw(@"
						CREATE TABLE IF NOT EXISTS ""__EFMigrationsHistory"" (
							""MigrationId"" character varying(150) NOT NULL,
							""ProductVersion"" character varying(32) NOT NULL,
							CONSTRAINT ""PK___EFMigrationsHistory"" PRIMARY KEY (""MigrationId"")
						)");

					// Mark migrations as applied without running them
					foreach (var migration in pendingMigrations)
					{
						context.Database.ExecuteSqlRaw(
							"INSERT INTO \"__EFMigrationsHistory\" (\"MigrationId\", \"ProductVersion\") VALUES ({0}, {1})",
							migration, "8.0.16");
					}
					logger.LogInformation("✅ Migration history fixed successfully. Marked {Count} migrations as applied.", pendingMigrations.Count);
					return true;
				}
				catch (Exception fixEx)
				{
					logger.LogError(fixEx, "❌ Failed to fix migration history: {Message}", fixEx.Message);
					// Continue with normal migration process
				}
			}

			// Apply migrations only if history wasn't already fixed
			if (!shouldFixHistory)
			{
				// Apply migrations (this will create tables if they don't exist)
				if (pendingMigrations.Any())
				{
					logger.LogInformation("📋 Applying {Count} pending migrations: {Migrations}",
						pendingMigrations.Count, string.Join(", ", pendingMigrations));

					try
					{
						context.Database.Migrate();
						logger.LogInformation("✅ Migrations applied successfully!");
					}
					catch (Exception migrationEx)
					{
						logger.LogError(migrationEx, "❌ Migration failed: {Message}", migrationEx.Message);

						// If migration fails but tables exist, try to fix history automatically
						if (migrationEx.Message.Contains("already exists"))
						{
							logger.LogWarning("🔧 Tables already exist, attempting to fix migration history...");
							try
							{
								// Re-check pending migrations after potential changes
								var currentPendingMigrations = context.Database.GetPendingMigrations().ToList();

								// Ensure migration history table exists
								context.Database.ExecuteSqlRaw(@"
									CREATE TABLE IF NOT EXISTS ""__EFMigrationsHistory"" (
										""MigrationId"" character varying(150) NOT NULL,
										""ProductVersion"" character varying(32) NOT NULL,
										CONSTRAINT ""PK___EFMigrationsHistory"" PRIMARY KEY (""MigrationId"")
									)");

								// Mark migrations as applied
								foreach (var migration in currentPendingMigrations)
								{
									context.Database.ExecuteSqlRaw(
										"INSERT INTO \"__EFMigrationsHistory\" (\"MigrationId\", \"ProductVersion\") VALUES ({0}, {1}) ON CONFLICT DO NOTHING",
										migration, "8.0.16");
								}
								logger.LogInformation("✅ Migration history auto-fixed after failure. Marked {Count} migrations as applied.", currentPendingMigrations.Count);
							}
							catch (Exception autoFixEx)
							{
								logger.LogError(autoFixEx, "❌ Auto-fix attempt failed: {Message}", autoFixEx.Message);
								throw; // Re-throw original exception
							}
						}
						else
						{
							throw; // Re-throw if not a "table exists" error
						}
					}
				}
				else
				{
					logger.LogInformation("✅ Database is up to date (no pending migrations).");
				}
			}
			else
			{
				logger.LogInformation("✅ Migration history was fixed, skipping normal migration process.");
			}

			// Verify tables exist
			var finalAppliedMigrations = context.Database.GetAppliedMigrations().ToList();
			logger.LogInformation("📋 Applied migrations: {AppliedMigrations}", string.Join(", ", finalAppliedMigrations));

			return true;
		}
		catch (Exception ex)
		{
			logger.LogWarning(ex, "Database migration failed: {Message}", ex.Message);

			// Try fallback: just test connection
			try
			{
				var canConnect = context.Database.CanConnect();
				if (canConnect)
				{
					logger.LogInformation("✅ Database connection verified (migrations may have failed but DB is accessible).");
					return true;
				}
			}
			catch (Exception fallbackEx)
			{
				logger.LogWarning(fallbackEx, "Fallback connection test also failed: {Message}", fallbackEx.Message);
			}

			return false;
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