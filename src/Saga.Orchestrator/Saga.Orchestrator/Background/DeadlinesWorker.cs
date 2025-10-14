using Saga.Orchestrator.Infrastructure.Repositories;
using Saga.Orchestrator.Services;

namespace Saga.Orchestrator.Background;

public class DeadlinesWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DeadlinesWorker> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(30);

    public DeadlinesWorker(IServiceProvider serviceProvider, ILogger<DeadlinesWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DeadlinesWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ICheckoutSagaRepository>();
                var orchestrator = scope.ServiceProvider.GetRequiredService<ICheckoutSagaOrchestrator>();
                var now = DateTimeOffset.UtcNow;

                // Process expired quotes
                await ProcessExpiredQuotesAsync(repo, orchestrator, now, stoppingToken);

                // Process expired reservations
                await ProcessExpiredReservationsAsync(repo, orchestrator, now, stoppingToken);

                // Process payment timeouts
                await ProcessPaymentTimeoutsAsync(repo, orchestrator, now, stoppingToken);

                // Process pending compensations
                await ProcessPendingCompensationsAsync(repo, orchestrator, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeadlinesWorker execution");
            }

            try
            {
                await Task.Delay(_interval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Host is shutting down
            }
        }

        _logger.LogInformation("DeadlinesWorker stopped");
    }

    private async Task ProcessExpiredQuotesAsync(
        ICheckoutSagaRepository repo,
        ICheckoutSagaOrchestrator orchestrator,
        DateTimeOffset now,
        CancellationToken ct)
    {
        try
        {
            var expiredQuotes = await repo.ListDueForQuoteExpiryAsync(now, ct);
            if (expiredQuotes.Count == 0) return;

            _logger.LogInformation("Processing {Count} expired quotes", expiredQuotes.Count);

            foreach (var saga in expiredQuotes)
            {
                try
                {
                    saga.MarkExpired("quote_expired");
                    await repo.TrySaveChangesAsync(ct);
                    _logger.LogInformation("Saga {SagaId} quote expired", saga.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to mark quote expired for saga {SagaId}", saga.Id);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing expired quotes");
        }
    }

    private async Task ProcessExpiredReservationsAsync(
        ICheckoutSagaRepository repo,
        ICheckoutSagaOrchestrator orchestrator,
        DateTimeOffset now,
        CancellationToken ct)
    {
        try
        {
            var expiredReservations = await repo.ListDueForReservationExpiryAsync(now, ct);
            if (expiredReservations.Count == 0) return;

            _logger.LogInformation("Processing {Count} expired reservations", expiredReservations.Count);

            foreach (var saga in expiredReservations)
            {
                try
                {
                    saga.StartCompensation("reservation_expired");
                    await repo.TrySaveChangesAsync(ct);

                    // Trigger compensation via orchestrator
                    await orchestrator.ProcessPendingCompensationsAsync(ct);

                    _logger.LogInformation("Saga {SagaId} reservation expired, compensation triggered", saga.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process reservation expiry for saga {SagaId}", saga.Id);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing expired reservations");
        }
    }

    private async Task ProcessPaymentTimeoutsAsync(
        ICheckoutSagaRepository repo,
        ICheckoutSagaOrchestrator orchestrator,
        DateTimeOffset now,
        CancellationToken ct)
    {
        try
        {
            var timedOutPayments = await repo.ListDueForPaymentTimeoutAsync(now, ct);
            if (timedOutPayments.Count == 0) return;

            _logger.LogInformation("Processing {Count} payment timeouts", timedOutPayments.Count);

            foreach (var saga in timedOutPayments)
            {
                try
                {
                    saga.StartCompensation("payment_timeout");
                    await repo.TrySaveChangesAsync(ct);

                    // Trigger compensation via orchestrator
                    await orchestrator.ProcessPendingCompensationsAsync(ct);

                    _logger.LogInformation("Saga {SagaId} payment timed out, compensation triggered", saga.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process payment timeout for saga {SagaId}", saga.Id);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment timeouts");
        }
    }

    private async Task ProcessPendingCompensationsAsync(
        ICheckoutSagaRepository repo,
        ICheckoutSagaOrchestrator orchestrator,
        CancellationToken ct)
    {
        try
        {
            await orchestrator.ProcessPendingCompensationsAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing pending compensations");
        }
    }
}