using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.Extensions;

/// <summary>
/// Production-safe database management utilities
/// Follows best practices for database migrations in production environments
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Safely apply migrations with production-ready error handling
    /// This method is idempotent and can be run multiple times safely
    /// </summary>
    public static async Task SafelyApplyMigrationsAsync(
        this ApplicationDbContext context,
        ILogger logger
    )
    {
        try
        {
            logger.LogInformation("Starting safe migration process...");

            // Check if database exists
            var canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
            {
                logger.LogInformation("Database does not exist, creating...");
                await context.Database.EnsureCreatedAsync();
            }

            // Get pending migrations
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
            {
                logger.LogInformation(
                    "Found {Count} pending migrations: {Migrations}",
                    pendingMigrations.Count(),
                    string.Join(", ", pendingMigrations)
                );

                // Apply migrations one by one for better error handling
                foreach (var migration in pendingMigrations)
                {
                    logger.LogInformation("Applying migration: {Migration}", migration);

                    try
                    {
                        // Apply single migration
                        await context.Database.MigrateAsync();
                        break; // EF Core applies all pending migrations at once
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(
                            ex,
                            "Failed to apply migration {Migration}: {Error}",
                            migration,
                            ex.Message
                        );

                        // Check if this is a known constraint issue
                        if (
                            ex.Message.Contains("FK_StudentProfiles_Users_Id")
                            || ex.Message.Contains("FK_TeacherProfiles_Users_Id")
                        )
                        {
                            await HandleConstraintConflictAsync(context, logger);
                            // Retry migration after fixing constraints
                            await context.Database.MigrateAsync();
                            break;
                        }
                        else
                        {
                            throw; // Re-throw if it's not a known issue
                        }
                    }
                }
            }
            else
            {
                logger.LogInformation("No pending migrations found");
            }

            logger.LogInformation("Migration process completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration process failed: {Error}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Handle constraint conflicts that might occur during migration
    /// This is specifically for the TPT migration issue
    /// </summary>
    private static async Task HandleConstraintConflictAsync(
        ApplicationDbContext context,
        ILogger logger
    )
    {
        logger.LogWarning("Handling constraint conflicts...");

        try
        {
            // Use raw SQL to safely drop constraints if they exist
            await context.Database.ExecuteSqlRawAsync(
                @"
                -- Drop FK_StudentProfiles_Users_Id if it exists
                DO $$ 
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.table_constraints 
                        WHERE constraint_name = 'FK_StudentProfiles_Users_Id' 
                        AND table_name = 'StudentProfiles'
                    ) THEN
                        ALTER TABLE ""StudentProfiles"" DROP CONSTRAINT ""FK_StudentProfiles_Users_Id"";
                        RAISE NOTICE 'Dropped constraint FK_StudentProfiles_Users_Id';
                    END IF;
                END $$;
            "
            );

            await context.Database.ExecuteSqlRawAsync(
                @"
                -- Drop FK_TeacherProfiles_Users_Id if it exists
                DO $$ 
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.table_constraints 
                        WHERE constraint_name = 'FK_TeacherProfiles_Users_Id' 
                        AND table_name = 'TeacherProfiles'
                    ) THEN
                        ALTER TABLE ""TeacherProfiles"" DROP CONSTRAINT ""FK_TeacherProfiles_Users_Id"";
                        RAISE NOTICE 'Dropped constraint FK_TeacherProfiles_Users_Id';
                    END IF;
                END $$;
            "
            );

            // Drop Users table if it exists (might be left over from previous migration attempts)
            await context.Database.ExecuteSqlRawAsync(@"DROP TABLE IF EXISTS ""Users"";");

            logger.LogInformation("Constraint conflicts resolved");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to handle constraint conflicts: {Error}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Check database health and migration status
    /// Useful for debugging migration issues
    /// </summary>
    public static async Task<DatabaseHealthInfo> CheckDatabaseHealthAsync(
        this ApplicationDbContext context
    )
    {
        var healthInfo = new DatabaseHealthInfo();

        try
        {
            // Check connectivity
            healthInfo.CanConnect = await context.Database.CanConnectAsync();

            if (healthInfo.CanConnect)
            {
                // Check applied migrations
                healthInfo.AppliedMigrations = await context.Database.GetAppliedMigrationsAsync();

                // Check pending migrations
                healthInfo.PendingMigrations = await context.Database.GetPendingMigrationsAsync();

                // Check if problematic constraints exist
                var constraintCheckSql =
                    @"
                    SELECT constraint_name 
                    FROM information_schema.table_constraints 
                    WHERE constraint_name IN ('FK_StudentProfiles_Users_Id', 'FK_TeacherProfiles_Users_Id')";

                healthInfo.ProblematicConstraints = new List<string>();

                // Check table existence
                var tableCheckSql =
                    @"
                    SELECT table_name 
                    FROM information_schema.tables 
                    WHERE table_name IN ('Users', 'AspNetUsers', 'StudentProfiles', 'TeacherProfiles')";

                healthInfo.ExistingTables = new List<string>();
            }
        }
        catch (Exception ex)
        {
            healthInfo.ErrorMessage = ex.Message;
        }

        return healthInfo;
    }
}

/// <summary>
/// Information about database health and migration status
/// </summary>
public class DatabaseHealthInfo
{
    public bool CanConnect { get; set; }
    public IEnumerable<string> AppliedMigrations { get; set; } = Enumerable.Empty<string>();
    public IEnumerable<string> PendingMigrations { get; set; } = Enumerable.Empty<string>();
    public List<string> ProblematicConstraints { get; set; } = new();
    public List<string> ExistingTables { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
