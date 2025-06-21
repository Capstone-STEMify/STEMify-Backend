using Classroom.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Classroom.API.Services;

/// <summary>
/// Background service responsible for Classroom database initialization and seeding
/// Follows the same pattern as Identity service for consistent startup behavior
/// </summary>
public class DatabaseInitializationHostedService : BackgroundService
{
	private readonly IServiceProvider _serviceProvider;
	private readonly ILogger<DatabaseInitializationHostedService> _logger;
	private readonly DatabaseInitializationService _dbInitService;
	private readonly IHostEnvironment _environment;

	public DatabaseInitializationHostedService(
		IServiceProvider serviceProvider,
		ILogger<DatabaseInitializationHostedService> logger,
		DatabaseInitializationService dbInitService,
		IHostEnvironment environment)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
		_dbInitService = dbInitService;
		_environment = environment;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		try
		{
			_logger.LogInformation("🎯 Starting background Classroom database initialization...");

			// Wait for app to be partially initialized
			await Task.Delay(2000, stoppingToken);

			await InitializeDatabaseAsync(stoppingToken);

			// Mark database as initialized for health checks
			_dbInitService.MarkAsInitialized();
			_logger.LogInformation("✅ Classroom database initialization completed and marked as ready");
		}
		catch (OperationCanceledException)
		{
			_logger.LogInformation("Classroom database initialization was cancelled");
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "🔥 CRITICAL: Background Classroom database initialization failed");
			_dbInitService.MarkAsFailed(ex);
		}
	}

	private async Task InitializeDatabaseAsync(CancellationToken cancellationToken)
	{
		using var scope = _serviceProvider.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ClassroomDbContext>();
		var seeder = scope.ServiceProvider.GetRequiredService<ClassroomDbContextSeed>();

		_logger.LogInformation("=== 🚀 STARTING CLASSROOM DATABASE INITIALIZATION ===");
		_logger.LogInformation("🌍 Environment: {Environment}", _environment.EnvironmentName);

		// Initialize database with retry logic
		await InitializeDatabaseWithRetry(context, cancellationToken);

		// Perform seeding
		await SeedDatabaseAsync(seeder, cancellationToken);
	}

	private async Task InitializeDatabaseWithRetry(ClassroomDbContext context, CancellationToken cancellationToken)
	{
		_logger.LogInformation("⏳ Waiting for PostgreSQL to be fully ready...");
		await Task.Delay(15000, cancellationToken); // Wait longer than Identity

		const int maxRetries = 10;
		const int retryDelayMs = 8000;

		for (int retryCount = 1; retryCount <= maxRetries; retryCount++)
		{
			try
			{
				_logger.LogInformation("🔄 Classroom database initialization attempt {RetryCount}/{MaxRetries}...", retryCount, maxRetries);

				// Test connection
				await context.Database.OpenConnectionAsync(cancellationToken);
				await context.Database.CloseConnectionAsync();
				_logger.LogInformation("✅ PostgreSQL connection successful");

				// Apply migrations
				_logger.LogInformation("🏗️ Applying Classroom database migrations...");
				await context.Database.MigrateAsync(cancellationToken);
				_logger.LogInformation("✅ Classroom migrations applied successfully");

				_logger.LogInformation("🎉 Classroom database initialization completed successfully!");
				return;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "⚠️ Classroom database initialization attempt {RetryCount} failed: {Message}", retryCount, ex.Message);

				if (retryCount < maxRetries)
				{
					_logger.LogInformation("⏳ Retrying in {Delay} seconds...", retryDelayMs / 1000);
					await Task.Delay(retryDelayMs, cancellationToken);
				}
				else
				{
					_logger.LogError("🔥 CRITICAL: Cannot initialize Classroom database after {MaxRetries} attempts.", maxRetries);
					throw;
				}
			}
		}
	}

	private async Task SeedDatabaseAsync(ClassroomDbContextSeed seeder, CancellationToken cancellationToken)
	{
		_logger.LogInformation("=== 🌱 STARTING CLASSROOM DATABASE SEEDING ===");

		// Additional delay before seeding
		await Task.Delay(3000, cancellationToken);

		const int maxSeedRetries = 5;
		const int seedRetryDelayMs = 5000;

		for (int seedRetryCount = 1; seedRetryCount <= maxSeedRetries; seedRetryCount++)
		{
			try
			{
				_logger.LogInformation("🌱 Classroom database seeding attempt {RetryCount}/{MaxRetries}...", seedRetryCount, maxSeedRetries);

				if (seedRetryCount > 1)
				{
					await Task.Delay(2000, cancellationToken);
				}

				await seeder.SeedAsync();
				_logger.LogInformation("🎉 Classroom database seeded successfully!");
				return;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "⚠️ Classroom database seeding attempt {RetryCount} failed: {Message}", seedRetryCount, ex.Message);

				if (seedRetryCount < maxSeedRetries)
				{
					_logger.LogInformation("⏳ Retrying seeding in {Delay} seconds...", seedRetryDelayMs / 1000);
					await Task.Delay(seedRetryDelayMs, cancellationToken);
				}
				else
				{
					_logger.LogError(ex, "🔥 Classroom database seeding failed after {MaxRetries} attempts. Application will continue but seed data may not be available.", maxSeedRetries);
				}
			}
		}
	}
}

/// <summary>
/// Service to track Classroom database initialization status for health checks
/// </summary>
public class DatabaseInitializationService
{
	private volatile bool _isInitialized = false;
	private Exception? _initializationException = null;

	public bool IsInitialized => _isInitialized;
	public Exception? InitializationException => _initializationException;

	public void MarkAsInitialized()
	{
		_isInitialized = true;
		_initializationException = null;
	}

	public void MarkAsFailed(Exception exception)
	{
		_isInitialized = false;
		_initializationException = exception;
	}
}

/// <summary>
/// Custom health check that waits for Classroom database initialization to complete
/// </summary>
public class DatabaseInitializationHealthCheck : IHealthCheck
{
	private readonly DatabaseInitializationService _dbInitService;

	public DatabaseInitializationHealthCheck(DatabaseInitializationService dbInitService)
	{
		_dbInitService = dbInitService;
	}

	public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
	{
		if (_dbInitService.IsInitialized)
		{
			return Task.FromResult(HealthCheckResult.Healthy("Classroom database initialization completed successfully"));
		}

		if (_dbInitService.InitializationException != null)
		{
			return Task.FromResult(HealthCheckResult.Unhealthy("Classroom database initialization failed", _dbInitService.InitializationException));
		}

		return Task.FromResult(HealthCheckResult.Degraded("Classroom database initialization in progress"));
	}
}