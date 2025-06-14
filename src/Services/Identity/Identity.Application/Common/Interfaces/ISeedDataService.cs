using Identity.Domain.Constants;

namespace Identity.Application.Common.Interfaces;

/// <summary>
/// Application service for managing seed data operations
/// Defines use cases for data seeding without implementation details
/// </summary>
public interface ISeedDataService
{
    /// <summary>
    /// Seed all required system data
    /// This is a use case that orchestrates all seeding operations
    /// </summary>
    Task<SeedResult> SeedAllDataAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Seed user data only
    /// </summary>
    Task<SeedResult> SeedUsersAsync(IEnumerable<UserSeedData> users, CancellationToken cancellationToken = default);

    /// <summary>
    /// Seed OAuth applications and scopes
    /// </summary>
    Task<SeedResult> SeedOAuthDataAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if system needs seeding
    /// </summary>
    Task<bool> RequiresSeedingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Validate seed data before seeding
    /// </summary>
    Task<ValidationResult> ValidateSeedDataAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of seed operation with detailed information
/// </summary>
public record SeedResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public Dictionary<string, object> Details { get; init; } = new();
    public TimeSpan Duration { get; init; }
    public Exception? Exception { get; init; }

    public static SeedResult Successful(string message, Dictionary<string, object>? details = null, TimeSpan duration = default)
        => new()
        {
            Success = true,
            Message = message,
            Details = details ?? new(),
            Duration = duration
        };

    public static SeedResult Failed(string message, Exception? exception = null, TimeSpan duration = default)
        => new()
        {
            Success = false,
            Message = message,
            Exception = exception,
            Duration = duration
        };
}

/// <summary>
/// Validation result for seed data
/// </summary>
public record ValidationResult
{
    public bool IsValid { get; init; }
    public List<string> Errors { get; init; } = new();
    public List<string> Warnings { get; init; } = new();

    public static ValidationResult Valid() => new() { IsValid = true };

    public static ValidationResult Invalid(IEnumerable<string> errors, IEnumerable<string>? warnings = null)
        => new()
        {
            IsValid = false,
            Errors = errors.ToList(),
            Warnings = warnings?.ToList() ?? new()
        };
}