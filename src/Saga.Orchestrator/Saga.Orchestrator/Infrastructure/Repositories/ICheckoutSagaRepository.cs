using Microsoft.EntityFrameworkCore;
using Saga.Orchestrator.Domain;

namespace Saga.Orchestrator.Infrastructure.Repositories;

public interface ICheckoutSagaRepository
{
    Task<CheckoutSaga?> GetAsync(Guid id, CancellationToken ct);
    Task<CheckoutSaga?> FindBySagaKeyAsync(string sagaKey, CancellationToken ct);
    Task<CheckoutSaga?> FindByOrderIdAsync(int orderId, CancellationToken ct);
    Task<CheckoutSaga?> FindByQuoteIdAsync(string quoteId, CancellationToken ct);
    Task<CheckoutSaga?> FindByPaymentIntentIdAsync(int paymentIntentId, CancellationToken ct);
    Task<bool> TryAddProcessedEventAsync(string provider, string eventId, CancellationToken ct);
    Task AddAsync(CheckoutSaga saga, CancellationToken ct);
    Task<bool> TrySaveChangesAsync(CancellationToken ct);
    Task<List<CheckoutSaga>> ListDueForQuoteExpiryAsync(DateTimeOffset now, CancellationToken ct);
    Task<List<CheckoutSaga>> ListDueForReservationExpiryAsync(DateTimeOffset now, CancellationToken ct);
    Task<List<CheckoutSaga>> ListDueForPaymentTimeoutAsync(DateTimeOffset now, CancellationToken ct);
    Task<List<CheckoutSaga>> ListPendingCompensationAsync(CancellationToken ct);
    Task AddOutboxMessageAsync(SagaOutboxMessage message, CancellationToken ct);
    Task<List<SagaOutboxMessage>> GetPendingOutboxMessagesAsync(int batchSize, CancellationToken ct);
    Task MarkOutboxMessageProcessedAsync(Guid messageId, CancellationToken ct);
}

public class CheckoutSagaRepository : ICheckoutSagaRepository
{
    private readonly SagaDbContext _db;
    private readonly ILogger<CheckoutSagaRepository> _logger;

    public CheckoutSagaRepository(SagaDbContext db, ILogger<CheckoutSagaRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public Task<CheckoutSaga?> GetAsync(Guid id, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<CheckoutSaga?> FindBySagaKeyAsync(string sagaKey, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.SagaKey == sagaKey, ct);

    public Task<CheckoutSaga?> FindByOrderIdAsync(int orderId, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.OrderId == orderId, ct);

    public Task<CheckoutSaga?> FindByQuoteIdAsync(string quoteId, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.QuoteId == quoteId, ct);

    public Task<CheckoutSaga?> FindByPaymentIntentIdAsync(int paymentIntentId, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.PaymentIntentId == paymentIntentId, ct);

    public async Task AddAsync(CheckoutSaga saga, CancellationToken ct) =>
        await _db.CheckoutSagas.AddAsync(saga, ct);

    public async Task<bool> TrySaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency conflict while saving saga");
            return false;
        }
    }

    public async Task<bool> TryAddProcessedEventAsync(string provider, string eventId, CancellationToken ct)
    {
        try
        {
            var exists = await _db.ProcessedWebhookEvents
                .AnyAsync(x => x.Provider == provider && x.EventId == eventId, ct);

            if (exists) return false;

            await _db.ProcessedWebhookEvents.AddAsync(new ProcessedWebhookEvent
            {
                Provider = provider,
                EventId = eventId,
                ReceivedAt = DateTimeOffset.UtcNow
            }, ct);

            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Unique constraint violation - already processed
            return false;
        }
    }

    public Task<List<CheckoutSaga>> ListDueForQuoteExpiryAsync(DateTimeOffset now, CancellationToken ct) =>
        _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.Quoted && x.QuoteExpiresAt <= now)
            .ToListAsync(ct);

    public Task<List<CheckoutSaga>> ListDueForReservationExpiryAsync(DateTimeOffset now, CancellationToken ct) =>
        _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.Reserved && x.ReservationExpiresAt <= now)
            .ToListAsync(ct);

    public Task<List<CheckoutSaga>> ListDueForPaymentTimeoutAsync(DateTimeOffset now, CancellationToken ct) =>
        _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.PaymentPending && x.PaymentTimeoutAt <= now)
            .ToListAsync(ct);

    public Task<List<CheckoutSaga>> ListPendingCompensationAsync(CancellationToken ct) =>
        _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.Compensating)
            .ToListAsync(ct);

    public async Task AddOutboxMessageAsync(SagaOutboxMessage message, CancellationToken ct) =>
        await _db.OutboxMessages.AddAsync(message, ct);

    public Task<List<SagaOutboxMessage>> GetPendingOutboxMessagesAsync(int batchSize, CancellationToken ct) =>
        _db.OutboxMessages
            .Where(x => !x.Processed && x.RetryCount < 5)
            .OrderBy(x => x.CreatedAt)
            .Take(batchSize)
            .ToListAsync(ct);

    public async Task MarkOutboxMessageProcessedAsync(Guid messageId, CancellationToken ct)
    {
        var message = await _db.OutboxMessages.FindAsync(new object[] { messageId }, ct);
        if (message != null)
        {
            message.Processed = true;
            message.ProcessedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}