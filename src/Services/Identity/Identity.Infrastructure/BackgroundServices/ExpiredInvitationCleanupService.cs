using Identity.Application.Common.Interfaces.Repositories;
using Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.BackgroundServices;

/// <summary>
/// Background service that periodically cleans up expired invitations
/// Runs every 6 hours to mark expired invitations as Expired
/// </summary>
public class ExpiredInvitationCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ExpiredInvitationCleanupService> _logger;
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(6);

    public ExpiredInvitationCleanupService(
        IServiceProvider serviceProvider,
        ILogger<ExpiredInvitationCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ExpiredInvitationCleanupService started");

        try
        {
            // Wait for database to be ready (migrations applied and Invitations table exists)
            await WaitForDatabaseReadyAsync(stoppingToken);

            // Run once on startup after DB is ready
            await CleanupExpiredInvitationsAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_cleanupInterval, stoppingToken);
                    await CleanupExpiredInvitationsAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    // Expected when service is stopping
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in ExpiredInvitationCleanupService cleanup cycle. Will retry next interval.");
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("ExpiredInvitationCleanupService cancelled during startup");
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Fatal error in ExpiredInvitationCleanupService. Service will stop but app will continue.");
        }

        _logger.LogInformation("ExpiredInvitationCleanupService stopped");
    }

    private async Task WaitForDatabaseReadyAsync(CancellationToken cancellationToken)
    {
        const int maxAttempts = 30;
        var delay = TimeSpan.FromSeconds(2);

        for (var attempt = 1; attempt <= maxAttempts && !cancellationToken.IsCancellationRequested; attempt++)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Ensure we can connect
                if (!await db.Database.CanConnectAsync(cancellationToken))
                {
                    _logger.LogInformation("DB not connectable yet (attempt {Attempt}/{Max}). Retrying...", attempt, maxAttempts);
                }
                else
                {
                    // Ensure no pending migrations
                    var pending = await db.Database.GetPendingMigrationsAsync(cancellationToken);
                    if (!pending.Any())
                    {
                        // Ensure Invitations table exists
                        var exists = await db.Database.ExecuteSqlRawAsync(
                            "SELECT 1 FROM pg_class WHERE relname = 'Invitations' AND relkind = 'r'",
                            cancellationToken
                        );

                        if (exists >= 0) // ExecuteSqlRawAsync returns rows affected; simply means query executed
                        {
                            _logger.LogInformation("Database ready for ExpiredInvitationCleanupService");
                            return;
                        }
                    }

                    _logger.LogInformation("DB ready but migrations pending (attempt {Attempt}/{Max}). Retrying...", attempt, maxAttempts);
                }
            }
            catch (PostgresException pg) when (pg.SqlState == "42P01")
            {
                // Table does not exist yet
                _logger.LogInformation("Invitations table not found yet (attempt {Attempt}/{Max}). Retrying...", attempt, maxAttempts);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Waiting for DB readiness failed (attempt {Attempt}/{Max}). Retrying...", attempt, maxAttempts);
            }

            await Task.Delay(delay, cancellationToken);
        }

        _logger.LogWarning("Proceeding without confirmed DB readiness after max attempts");
    }

    private async Task CleanupExpiredInvitationsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var invitationRepository = scope.ServiceProvider.GetRequiredService<IInvitationRepository>();

        try
        {
            _logger.LogInformation("Starting cleanup of expired invitations");

            var expiredInvitations = await invitationRepository.GetExpiredInvitationsAsync(cancellationToken);

            if (!expiredInvitations.Any())
            {
                _logger.LogInformation("No expired invitations found");
                return;
            }

            _logger.LogInformation("Found {Count} expired invitations to mark", expiredInvitations.Count);

            var markedCount = 0;
            foreach (var invitation in expiredInvitations)
            {
                try
                {
                    invitation.MarkAsExpired();
                    await invitationRepository.UpdateAsync(invitation, cancellationToken);
                    markedCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex,
                        "Failed to mark invitation {InvitationId} as expired",
                        invitation.Id);
                }
            }

            _logger.LogInformation(
                "Cleanup completed: {MarkedCount} invitations marked as expired",
                markedCount);
        }
        catch (PostgresException pg) when (pg.SqlState == "42P01")
        {
            _logger.LogWarning(pg, "Invitations table not found during cleanup. Will retry on next interval.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during expired invitation cleanup. Will retry on next interval.");
        }
    }
}
