using Identity.Application.Common.Interfaces;
using Identity.Domain.Constants;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Identity.Infrastructure.Services;

/// <summary>
/// Infrastructure implementation of seed data service
/// Contains actual database operations and external service calls
/// </summary>
public class SeedDataService : ISeedDataService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IOpenIddictConfigurationService _openIddictService;
    private readonly IDatabaseHealthService _databaseHealthService;
    private readonly ILogger<SeedDataService> _logger;

    public SeedDataService(
        UserManager<ApplicationUser> userManager,
        IOpenIddictConfigurationService openIddictService,
        IDatabaseHealthService databaseHealthService,
        ILogger<SeedDataService> logger)
    {
        _userManager = userManager;
        _openIddictService = openIddictService;
        _databaseHealthService = databaseHealthService;
        _logger = logger;
    }

    public async Task<SeedResult> SeedAllDataAsync(CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("🌱 Starting comprehensive data seeding...");

            // Check if database is ready
            if (!await _databaseHealthService.WaitForDatabaseReadyAsync())
            {
                return SeedResult.Failed("Database is not ready for seeding", duration: stopwatch.Elapsed);
            }

            // Check if seeding is required
            if (!await RequiresSeedingAsync(cancellationToken))
            {
                _logger.LogInformation("✅ System already seeded, skipping...");
                return SeedResult.Successful("System already seeded", duration: stopwatch.Elapsed);
            }

            // Validate seed data
            var validation = await ValidateSeedDataAsync(cancellationToken);
            if (!validation.IsValid)
            {
                var errorMessage = $"Seed data validation failed: {string.Join(", ", validation.Errors)}";
                return SeedResult.Failed(errorMessage, duration: stopwatch.Elapsed);
            }

            var details = new Dictionary<string, object>();

            // Seed OAuth data first
            var oauthResult = await SeedOAuthDataAsync(cancellationToken);
            details["OAuth"] = oauthResult;

            if (!oauthResult.Success)
            {
                return SeedResult.Failed($"OAuth seeding failed: {oauthResult.Message}",
                    oauthResult.Exception, stopwatch.Elapsed);
            }

            // Seed users
            var usersResult = await SeedUsersAsync(SeedDataConstants.DefaultUsers.All, cancellationToken);
            details["Users"] = usersResult;

            if (!usersResult.Success)
            {
                return SeedResult.Failed($"User seeding failed: {usersResult.Message}",
                    usersResult.Exception, stopwatch.Elapsed);
            }

            _logger.LogInformation("✅ All seed data operations completed successfully!");

            return SeedResult.Successful("All data seeded successfully", details, stopwatch.Elapsed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Comprehensive seeding failed");
            return SeedResult.Failed("Comprehensive seeding failed", ex, stopwatch.Elapsed);
        }
        finally
        {
            stopwatch.Stop();
        }
    }

    public async Task<SeedResult> SeedUsersAsync(IEnumerable<UserSeedData> users, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("🌱 Seeding users...");

            var details = new Dictionary<string, object>();
            var createdUsers = new List<string>();
            var skippedUsers = new List<string>();

            foreach (var userData in users)
            {
                if (!userData.IsValid())
                {
                    _logger.LogWarning("Invalid user data: {User}", userData.DisplayName);
                    continue;
                }

                var result = await CreateUserIfNotExistsAsync(userData);

                if (result.Created)
                {
                    createdUsers.Add(userData.DisplayName);
                    _logger.LogInformation("✅ Created user: {User}", userData.DisplayName);
                }
                else
                {
                    skippedUsers.Add(userData.DisplayName);
                    _logger.LogDebug("⏭️ User already exists: {User}", userData.DisplayName);
                }
            }

            details["CreatedUsers"] = createdUsers;
            details["SkippedUsers"] = skippedUsers;
            details["TotalProcessed"] = createdUsers.Count + skippedUsers.Count;

            var message = $"Users seeded: {createdUsers.Count} created, {skippedUsers.Count} skipped";
            _logger.LogInformation("✅ {Message}", message);

            return SeedResult.Successful(message, details, stopwatch.Elapsed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ User seeding failed");
            return SeedResult.Failed("User seeding failed", ex, stopwatch.Elapsed);
        }
        finally
        {
            stopwatch.Stop();
        }
    }

    public async Task<SeedResult> SeedOAuthDataAsync(CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("🌱 Seeding OAuth scopes and applications...");

            var details = new Dictionary<string, object>();

            // Seed scopes
            var scopesCreated = await _openIddictService.EnsureScopesExistAsync();
            details["ScopesCreated"] = scopesCreated;

            if (!scopesCreated)
            {
                return SeedResult.Failed("Failed to create OpenIddict scopes", duration: stopwatch.Elapsed);
            }

            // Seed applications
            var applicationsCreated = await _openIddictService.EnsureApplicationsExistAsync();
            details["ApplicationsCreated"] = applicationsCreated;

            if (!applicationsCreated)
            {
                return SeedResult.Failed("Failed to create OpenIddict applications", duration: stopwatch.Elapsed);
            }

            _logger.LogInformation("✅ OAuth data seeded successfully!");

            return SeedResult.Successful("OAuth data seeded successfully", details, stopwatch.Elapsed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ OAuth seeding failed");
            return SeedResult.Failed("OAuth seeding failed", ex, stopwatch.Elapsed);
        }
        finally
        {
            stopwatch.Stop();
        }
    }

    public async Task<bool> RequiresSeedingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if admin user exists
            var adminExists = await _userManager.FindByEmailAsync(SeedDataConstants.DefaultUsers.Administrator.Email) != null;

            // System needs seeding if admin doesn't exist
            return !adminExists;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not check if seeding is required, assuming it is");
            return true;
        }
    }

    public async Task<ValidationResult> ValidateSeedDataAsync(CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var warnings = new List<string>();

        // Validate users
        foreach (var user in SeedDataConstants.DefaultUsers.All)
        {
            if (!user.IsValid())
            {
                errors.Add($"Invalid user data: {user.DisplayName}");
            }
        }

        // Validate OAuth data
        if (SeedDataConstants.OAuth.DefaultScopes.Length == 0)
        {
            errors.Add("No OAuth scopes defined");
        }

        if (SeedDataConstants.OAuth.DefaultApplications.Length == 0)
        {
            warnings.Add("No OAuth applications defined");
        }

        return errors.Any()
            ? ValidationResult.Invalid(errors, warnings)
            : ValidationResult.Valid();
    }

    #region Private Methods

    private async Task<(bool Created, bool Success)> CreateUserIfNotExistsAsync(UserSeedData userData)
    {
        var existingUser = await _userManager.FindByEmailAsync(userData.Email);
        if (existingUser != null)
        {
            return (false, true); // User exists, operation successful
        }

        var user = new ApplicationUser
        {
            UserName = userData.Email,
            Email = userData.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, userData.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, userData.Role);
            return (true, true); // User created successfully
        }

        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        _logger.LogWarning("Failed to create user {Email}: {Errors}", userData.Email, errors);

        return (false, false); // User creation failed
    }

    #endregion
}