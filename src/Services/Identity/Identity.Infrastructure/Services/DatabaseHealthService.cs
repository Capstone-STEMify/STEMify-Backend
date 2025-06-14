using Identity.Application.Common.Interfaces;
using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Identity.Infrastructure.Services;

/// <summary>
/// Infrastructure implementation of database health service
/// Contains actual database connectivity checks
/// </summary>
public class DatabaseHealthService : IDatabaseHealthService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseHealthService> _logger;

    public DatabaseHealthService(
        ApplicationDbContext context,
        ILogger<DatabaseHealthService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> WaitForDatabaseReadyAsync(int timeoutSeconds = 30)
    {
        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromSeconds(timeoutSeconds);

        _logger.LogInformation("⏳ Waiting for database to be ready (timeout: {Timeout}s)...", timeoutSeconds);

        while (DateTime.UtcNow - startTime < timeout)
        {
            try
            {
                var status = await GetHealthStatusAsync();

                if (status.IsHealthy)
                {
                    _logger.LogInformation("✅ Database is ready! (Response time: {ResponseTime}ms)",
                        status.ResponseTime.TotalMilliseconds);
                    return true;
                }

                _logger.LogDebug("❌ Database not ready: {Error}. Retrying in 2 seconds...", status.LastError);
                await Task.Delay(2000); // Wait 2 seconds before retry
            }
            catch (Exception ex)
            {
                _logger.LogDebug("❌ Database connection failed: {Error}. Retrying in 2 seconds...", ex.Message);
                await Task.Delay(2000);
            }
        }

        _logger.LogWarning("⏰ Database readiness check timed out after {Timeout} seconds", timeoutSeconds);
        return false;
    }

    public async Task<bool> IsDatabaseAccessibleAsync()
    {
        try
        {
            await _context.Database.CanConnectAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogDebug("Database accessibility check failed: {Error}", ex.Message);
            return false;
        }
    }

    public async Task<bool> AreMigrationsUpToDateAsync()
    {
        try
        {
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
            return !pendingMigrations.Any();
        }
        catch (Exception ex)
        {
            _logger.LogDebug("Migration check failed: {Error}", ex.Message);
            return false;
        }
    }

    public async Task<DatabaseHealthStatus> GetHealthStatusAsync()
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Check basic connectivity
            var canConnect = await _context.Database.CanConnectAsync();

            if (!canConnect)
            {
                return DatabaseHealthStatus.Unhealthy("Cannot connect to database", stopwatch.Elapsed);
            }

            // Check migrations
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
            var migrationsUpToDate = !pendingMigrations.Any();

            if (!migrationsUpToDate)
            {
                var pendingCount = pendingMigrations.Count();
                return DatabaseHealthStatus.Unhealthy(
                    $"Database has {pendingCount} pending migrations",
                    stopwatch.Elapsed);
            }

            // Test a simple query to ensure tables exist
            var userCount = await _context.Users.CountAsync();
            _logger.LogDebug("Database health check passed. User count: {UserCount}", userCount);

            return DatabaseHealthStatus.Healthy(stopwatch.Elapsed);
        }
        catch (Exception ex)
        {
            _logger.LogDebug("Database health check failed: {Error}", ex.Message);
            return DatabaseHealthStatus.Unhealthy(ex.Message, stopwatch.Elapsed);
        }
        finally
        {
            stopwatch.Stop();
        }
    }
}