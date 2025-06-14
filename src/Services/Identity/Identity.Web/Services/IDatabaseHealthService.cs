namespace Identity.Web.Services;

public interface IDatabaseHealthService
{
    Task<DatabaseHealthResult> CheckDatabaseHealthAsync();
    Task<bool> WaitForDatabaseReadyAsync(int maxRetries = 20, int delaySeconds = 2);
    Task<bool> EnsureDatabaseAndMigrationsAsync();
}

public class DatabaseHealthResult
{
    public bool IsHealthy { get; set; }
    public bool CanConnect { get; set; }
    public bool TablesExist { get; set; }
    public List<string> AppliedMigrations { get; set; } = new();
    public List<string> PendingMigrations { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public bool RequiresMigrationHistoryFix { get; set; }
}