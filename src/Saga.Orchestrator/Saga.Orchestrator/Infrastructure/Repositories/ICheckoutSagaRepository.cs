using Microsoft.EntityFrameworkCore;
using Saga.Orchestrator.Domain;

namespace Saga.Orchestrator.Infrastructure.Repositories;

public interface ICheckoutSagaRepository
{
    Task<CheckoutSaga?> GetAsync(Guid id, CancellationToken ct);
    Task<CheckoutSaga?> FindByOrderIdAsync(string orderId, CancellationToken ct);
    Task<CheckoutSaga?> FindByQuoteIdAsync(string quoteId, CancellationToken ct);
    Task<CheckoutSaga?> FindByPaymentIntentIdAsync(string paymentIntentId, CancellationToken ct);
    Task<bool> TryAddProcessedEventAsync(string provider, string eventId, CancellationToken ct);
    Task AddAsync(CheckoutSaga saga, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<List<CheckoutSaga>> ListDueForQuoteExpiryAsync(DateTimeOffset now, CancellationToken ct);
    Task<List<CheckoutSaga>> ListDueForReservationExpiryAsync(DateTimeOffset now, CancellationToken ct);
    Task<List<CheckoutSaga>> ListDueForPaymentTimeoutAsync(DateTimeOffset now, CancellationToken ct);
}

public class CheckoutSagaRepository : ICheckoutSagaRepository
{
    private readonly SagaDbContext _db;

    public CheckoutSagaRepository(SagaDbContext db) => _db = db;

    public Task<CheckoutSaga?> GetAsync(Guid id, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.Id == id, ct)!;

    public Task<CheckoutSaga?> FindByOrderIdAsync(string orderId, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.OrderId == orderId, ct)!;

    public Task<CheckoutSaga?> FindByQuoteIdAsync(string quoteId, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.QuoteId == quoteId, ct)!;

    public Task<CheckoutSaga?> FindByPaymentIntentIdAsync(string paymentIntentId, CancellationToken ct) =>
        _db.CheckoutSagas.FirstOrDefaultAsync(x => x.PaymentIntentId == paymentIntentId, ct)!;

    public async Task AddAsync(CheckoutSaga saga, CancellationToken ct) => await _db.CheckoutSagas.AddAsync(saga, ct);

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);

    public async Task<bool> TryAddProcessedEventAsync(string provider, string eventId, CancellationToken ct)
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

    public Task<List<CheckoutSaga>> ListDueForQuoteExpiryAsync(DateTimeOffset now, CancellationToken ct)
    {
        return _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.Quoted && x.QuoteExpiresAt <= now)
            .ToListAsync(ct);
    }

    public Task<List<CheckoutSaga>> ListDueForReservationExpiryAsync(DateTimeOffset now, CancellationToken ct)
    {
        return _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.Reserved && x.ReservationExpiresAt <= now)
            .ToListAsync(ct);
    }

    public Task<List<CheckoutSaga>> ListDueForPaymentTimeoutAsync(DateTimeOffset now, CancellationToken ct)
    {
        return _db.CheckoutSagas
            .Where(x => x.Status == CheckoutSagaStatus.PaymentPending && x.PaymentTimeoutAt <= now)
            .ToListAsync(ct);
    }
}


