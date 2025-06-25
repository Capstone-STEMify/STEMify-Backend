using Identity.Application.Common.Interfaces;
using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Identity.Web.Services;

/// <summary>
/// Background service responsible for database initialization and seeding
/// Follows clean architecture by separating concerns from Program.cs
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
        IHostEnvironment environment
    )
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
            _logger.LogInformation("🎯 Starting background database initialization...");

            // Wait for app to be partially initialized
            await Task.Delay(1000, stoppingToken);

            await InitializeDatabaseAsync(stoppingToken);

            // Mark database as initialized for health checks
            _dbInitService.MarkAsInitialized();
            _logger.LogInformation("✅ Database initialization completed and marked as ready");
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Database initialization was cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "🔥 CRITICAL: Background database initialization failed");
            _dbInitService.MarkAsFailed(ex);
        }
    }

    private async Task InitializeDatabaseAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        _logger.LogInformation("=== 🚀 STARTING DATABASE INITIALIZATION ===");
        _logger.LogInformation("🌍 Environment: {Environment}", _environment.EnvironmentName);

        // Handle force recreation if needed
        await HandleForceDatabaseRecreation(context, cancellationToken);

        // Initialize database with retry logic
        await InitializeDatabaseWithRetry(context, cancellationToken);

        // Perform seeding
        await SeedDatabaseAsync(scope, cancellationToken);
    }

    private async Task HandleForceDatabaseRecreation(
        ApplicationDbContext context,
        CancellationToken cancellationToken
    )
    {
        var forceRecreate = Environment.GetEnvironmentVariable("FORCE_DB_RECREATE");
        _logger.LogInformation(
            "🔍 FORCE_DB_RECREATE environment variable: '{ForceRecreate}'",
            forceRecreate ?? "NULL"
        );

        if (forceRecreate?.ToLower() == "true")
        {
            _logger.LogWarning("🔄 FORCE_DB_RECREATE=true detected. Recreating database...");
            try
            {
                _logger.LogInformation("🗑️ Attempting to delete database...");
                await context.Database.EnsureDeletedAsync(cancellationToken);
                _logger.LogInformation("✅ Database deleted successfully.");
                await Task.Delay(2000, cancellationToken);
            }
            catch (Exception deleteEx)
            {
                _logger.LogError(
                    deleteEx,
                    "❌ Failed to delete database: {Message}",
                    deleteEx.Message
                );
            }
        }
    }

    private async Task InitializeDatabaseWithRetry(
        ApplicationDbContext context,
        CancellationToken cancellationToken
    )
    {
        _logger.LogInformation("⏳ Waiting for PostgreSQL to be fully ready...");
        await Task.Delay(10000, cancellationToken);

        const int maxRetries = 15;
        const int retryDelayMs = 8000;

        for (int retryCount = 1; retryCount <= maxRetries; retryCount++)
        {
            try
            {
                _logger.LogInformation(
                    "🔄 Database initialization attempt {RetryCount}/{MaxRetries}...",
                    retryCount,
                    maxRetries
                );

                // Test connection
                await TestDatabaseConnection(context, cancellationToken);

                // Create database and apply migrations
                await CreateDatabaseAndApplyMigrations(context, cancellationToken);

                _logger.LogInformation("🎉 Database initialization completed successfully!");
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "⚠️ Database initialization attempt {RetryCount} failed: {Message}",
                    retryCount,
                    ex.Message
                );

                if (retryCount < maxRetries)
                {
                    _logger.LogInformation("⏳ Retrying in {Delay} seconds...", retryDelayMs / 1000);
                    await Task.Delay(retryDelayMs, cancellationToken);
                }
                else
                {
                    _logger.LogError(
                        "🔥 CRITICAL: Cannot initialize database after {MaxRetries} attempts.",
                        maxRetries
                    );
                    throw;
                }
            }
        }
    }

    private async Task TestDatabaseConnection(
        ApplicationDbContext context,
        CancellationToken cancellationToken
    )
    {
        _logger.LogInformation("🔌 Testing PostgreSQL server and database...");

        var connectionString = context.Database.GetConnectionString();

        // Parse connection string to get database name and create server connection
        var connectionBuilder = new Npgsql.NpgsqlConnectionStringBuilder(connectionString);
        var databaseName = connectionBuilder.Database;
        var serverConnectionString = connectionBuilder.ConnectionString.Replace(
            $"Database={databaseName}",
            "Database=postgres"
        );

        _logger.LogInformation("🏗️ Checking if database '{DatabaseName}' exists...", databaseName);

        // Connect to postgres database to check if target database exists
        using (var serverConnection = new Npgsql.NpgsqlConnection(serverConnectionString))
        {
            await serverConnection.OpenAsync(cancellationToken);
            _logger.LogInformation("✅ Connected to PostgreSQL server");

            // Check if database exists
            using (
                var cmd = new Npgsql.NpgsqlCommand(
                    $"SELECT 1 FROM pg_database WHERE datname = '{databaseName}'",
                    serverConnection
                )
            )
            {
                var exists = await cmd.ExecuteScalarAsync(cancellationToken);

                if (exists == null)
                {
                    _logger.LogInformation(
                        "🔨 Database '{DatabaseName}' does not exist. Creating it...",
                        databaseName
                    );

                    // Create database
                    using (
                        var createCmd = new Npgsql.NpgsqlCommand(
                            $"CREATE DATABASE \"{databaseName}\"",
                            serverConnection
                        )
                    )
                    {
                        await createCmd.ExecuteNonQueryAsync(cancellationToken);
                        _logger.LogInformation(
                            "✅ Database '{DatabaseName}' created successfully",
                            databaseName
                        );
                    }
                }
                else
                {
                    _logger.LogInformation(
                        "✅ Database '{DatabaseName}' already exists",
                        databaseName
                    );
                }
            }
        }

        // Now test connection to the actual database
        await context.Database.OpenConnectionAsync(cancellationToken);
        await context.Database.CloseConnectionAsync();

        _logger.LogInformation("✅ PostgreSQL server and database are accessible");
    }

    private async Task CreateDatabaseAndApplyMigrations(
        ApplicationDbContext context,
        CancellationToken cancellationToken
    )
    {
        _logger.LogInformation("🏗️ Creating database and applying migrations...");

        await context.Database.EnsureCreatedAsync(cancellationToken);
        _logger.LogInformation("✅ Database structure created");

        var pendingMigrations = await context.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pendingMigrations.Any())
        {
            _logger.LogInformation(
                "📋 Applying {Count} pending migrations...",
                pendingMigrations.Count()
            );
            await context.Database.MigrateAsync(cancellationToken);
            _logger.LogInformation("✅ Migrations applied successfully");
        }
        else
        {
            _logger.LogInformation("✅ No pending migrations");
        }
    }

    private async Task SeedDatabaseAsync(IServiceScope scope, CancellationToken cancellationToken)
    {
        _logger.LogInformation("=== 🌱 STARTING DATABASE SEEDING ===");

        // Additional delay before seeding
        await Task.Delay(5000, cancellationToken);

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Verify tables exist
        if (!await VerifyRequiredTablesExist(context, cancellationToken))
        {
            _logger.LogError("❌ Required tables don't exist. Skipping seeding.");
            return;
        }

        // Perform seeding with retry
        await SeedWithRetry(scope, cancellationToken);

        _logger.LogInformation("🏁 Database initialization process completed");
    }

    private async Task<bool> VerifyRequiredTablesExist(
        ApplicationDbContext context,
        CancellationToken cancellationToken
    )
    {
        try
        {
            _logger.LogInformation("🔍 Verifying required tables exist...");

            // Check AspNetRoles table
            await context.Database.ExecuteSqlRawAsync(
                "SELECT COUNT(*) FROM \"AspNetRoles\" LIMIT 1",
                cancellationToken
            );
            _logger.LogInformation("✅ AspNetRoles table exists");

            // Check AspNetUsers table
            await context.Database.ExecuteSqlRawAsync(
                "SELECT COUNT(*) FROM \"AspNetUsers\" LIMIT 1",
                cancellationToken
            );
            _logger.LogInformation("✅ AspNetUsers table exists");

            _logger.LogInformation("✅ All required tables exist - ready for seeding");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to verify required tables: {Message}", ex.Message);
            return false;
        }
    }

    private async Task SeedWithRetry(IServiceScope scope, CancellationToken cancellationToken)
    {
        var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
        const int maxSeedRetries = 5;
        const int seedRetryDelayMs = 5000;

        for (int seedRetryCount = 1; seedRetryCount <= maxSeedRetries; seedRetryCount++)
        {
            try
            {
                _logger.LogInformation(
                    "🌱 Database seeding attempt {RetryCount}/{MaxRetries}...",
                    seedRetryCount,
                    maxSeedRetries
                );

                if (seedRetryCount > 1)
                {
                    await Task.Delay(2000, cancellationToken);
                }

                await seeder.SeedAsync(cancellationToken);
                _logger.LogInformation("🎉 Database seeded successfully!");
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "⚠️ Database seeding attempt {RetryCount} failed: {Message}",
                    seedRetryCount,
                    ex.Message
                );

                if (seedRetryCount < maxSeedRetries)
                {
                    _logger.LogInformation(
                        "⏳ Retrying seeding in {Delay} seconds...",
                        seedRetryDelayMs / 1000
                    );
                    await Task.Delay(seedRetryDelayMs, cancellationToken);
                }
                else
                {
                    _logger.LogError(
                        ex,
                        "🔥 Database seeding failed after {MaxRetries} attempts. Application will continue but default data may not be available.",
                        maxSeedRetries
                    );
                }
            }
        }
    }
}
