namespace Identity.Application.Common.Interfaces;

/// <summary>
/// Application interface for database health check operations
/// Clean Architecture compliant - interface in Application layer
/// </summary>
public interface IDatabaseHealthService
{
    /// <summary>
    /// Wait for database to be ready for operations
    /// </summary>
    /// <param name="timeoutSeconds">Maximum wait time in seconds</param>
    /// <returns>True if database is ready, false if timeout</returns>
    Task<bool> WaitForDatabaseReadyAsync(int timeoutSeconds = 30);

    /// <summary>
    /// Check if database is currently accessible
    /// </summary>
    /// <returns>True if accessible, false otherwise</returns>
    Task<bool> IsDatabaseAccessibleAsync();

    /// <summary>
    /// Check if all required migrations are applied
    /// </summary>
    /// <returns>True if migrations are up to date</returns>
    Task<bool> AreMigrationsUpToDateAsync();

    /// <summary>
    /// Get current database health status
    /// </summary>
    /// <returns>Database health information</returns>
    Task<DatabaseHealthStatus> GetHealthStatusAsync();
}

/// <summary>
/// Database health status information
/// </summary>
public record DatabaseHealthStatus
{
    public bool IsAccessible { get; init; }
    public bool MigrationsUpToDate { get; init; }
    public string? LastError { get; init; }
    public TimeSpan ResponseTime { get; init; }
    public DateTime CheckedAt { get; init; }

    public bool IsHealthy => IsAccessible && MigrationsUpToDate;

    public static DatabaseHealthStatus Healthy(TimeSpan responseTime) => new()
    {
        IsAccessible = true,
        MigrationsUpToDate = true,
        ResponseTime = responseTime,
        CheckedAt = DateTime.UtcNow
    };

    public static DatabaseHealthStatus Unhealthy(string error, TimeSpan responseTime) => new()
    {
        IsAccessible = false,
        MigrationsUpToDate = false,
        LastError = error,
        ResponseTime = responseTime,
        CheckedAt = DateTime.UtcNow
    };
}