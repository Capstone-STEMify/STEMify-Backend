using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Identity.Web.Services;

public class DatabaseHealthService : IDatabaseHealthService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseHealthService> _logger;

    public DatabaseHealthService(ApplicationDbContext context, ILogger<DatabaseHealthService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DatabaseHealthResult> CheckDatabaseHealthAsync()
    {
        var result = new DatabaseHealthResult();

        try
        {
            // Test connection
            result.CanConnect = await _context.Database.CanConnectAsync();

            if (!result.CanConnect)
            {
                result.ErrorMessage = "Cannot connect to database";
                return result;
            }

            // Check migration status
            result.AppliedMigrations = (await _context.Database.GetAppliedMigrationsAsync()).ToList();
            result.PendingMigrations = (await _context.Database.GetPendingMigrationsAsync()).ToList();

            // Check if tables exist
            result.TablesExist = await CheckEssentialTablesExistAsync();

            // Detect migration history corruption
            result.RequiresMigrationHistoryFix = !result.AppliedMigrations.Any()
                && result.PendingMigrations.Any()
                && result.TablesExist;

            result.IsHealthy = result.CanConnect &&
                (!result.PendingMigrations.Any() || result.RequiresMigrationHistoryFix);

            return result;
        }
        catch (Exception ex)
        {
            result.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Database health check failed");
            return result;
        }
    }

    public async Task<bool> WaitForDatabaseReadyAsync(int maxRetries = 20, int delaySeconds = 2)
    {
        for (int retry = 1; retry <= maxRetries; retry++)
        {
            _logger.LogInformation("Database readiness check attempt {Retry}/{MaxRetries}...", retry, maxRetries);

            try
            {
                var health = await CheckDatabaseHealthAsync();

                if (health.CanConnect && (health.TablesExist || !health.PendingMigrations.Any()))
                {
                    _logger.LogInformation("✅ Database is ready!");
                    return true;
                }

                _logger.LogWarning("Database not ready: CanConnect={CanConnect}, TablesExist={TablesExist}, PendingMigrations={PendingCount}",
                    health.CanConnect, health.TablesExist, health.PendingMigrations.Count);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Database readiness check failed: {Message}", ex.Message);
            }

            if (retry < maxRetries)
            {
                _logger.LogInformation("Retrying in {DelaySeconds} seconds...", delaySeconds);
                await Task.Delay(delaySeconds * 1000);
            }
        }

        _logger.LogError("❌ Database not ready after {MaxRetries} attempts", maxRetries);
        return false;
    }

    public async Task<bool> EnsureDatabaseAndMigrationsAsync()
    {
        try
        {
            var health = await CheckDatabaseHealthAsync();

            _logger.LogInformation("Database status: Applied={AppliedCount}, Pending={PendingCount}, TablesExist={TablesExist}",
                health.AppliedMigrations.Count, health.PendingMigrations.Count, health.TablesExist);

            if (health.RequiresMigrationHistoryFix)
            {
                _logger.LogWarning("🔧 Fixing migration history corruption...");
                return await FixMigrationHistoryAsync(health.PendingMigrations);
            }

            if (health.PendingMigrations.Any())
            {
                _logger.LogInformation("📋 Applying {Count} pending migrations...", health.PendingMigrations.Count);
                await _context.Database.MigrateAsync();
                _logger.LogInformation("✅ Migrations applied successfully!");
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to ensure database and migrations: {Message}", ex.Message);
            return false;
        }
    }

    private async Task<bool> CheckEssentialTablesExistAsync()
    {
        try
        {
            // Check if key tables exist by trying to query them
            await _context.Database.ExecuteSqlRawAsync("SELECT 1 FROM \"AspNetRoles\" LIMIT 1");
            return true;
        }
        catch
        {
            return false;
        }
    }

    private async Task<bool> FixMigrationHistoryAsync(List<string> pendingMigrations)
    {
        try
        {
            // Ensure migration history table exists
            await _context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS ""__EFMigrationsHistory"" (
                    ""MigrationId"" character varying(150) NOT NULL,
                    ""ProductVersion"" character varying(32) NOT NULL,
                    CONSTRAINT ""PK___EFMigrationsHistory"" PRIMARY KEY (""MigrationId"")
                )");

            // Mark migrations as applied
            foreach (var migration in pendingMigrations)
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "INSERT INTO \"__EFMigrationsHistory\" (\"MigrationId\", \"ProductVersion\") VALUES ({0}, {1}) ON CONFLICT DO NOTHING",
                    migration, "8.0.16");
            }

            _logger.LogInformation("✅ Migration history fixed. Marked {Count} migrations as applied.", pendingMigrations.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to fix migration history: {Message}", ex.Message);
            return false;
        }
    }
}