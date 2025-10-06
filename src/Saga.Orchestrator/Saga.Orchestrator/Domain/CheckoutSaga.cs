namespace Saga.Orchestrator.Domain;

public enum CheckoutSagaStatus
{
    Started = 0,
    Quoted = 1,
    OrderCreated = 2,
    Reserved = 3,
    PaymentPending = 4,
    Paid = 5,
    Failed = 6,
    Expired = 7,
}

public class CheckoutSaga
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? SagaKey { get; set; } // optional external key (orderId,...)

    public CheckoutSagaStatus Status { get; private set; } = CheckoutSagaStatus.Started;

    public string UserId { get; set; } = default!;
    public string CartId { get; set; } = default!;

    public string? QuoteId { get; private set; }
    public DateTimeOffset? QuoteExpiresAt { get; private set; }

    public string? OrderId { get; private set; }

    public string? PaymentProvider { get; private set; }
    public string? PaymentIntentId { get; private set; }

    public string Currency { get; set; } = "VND";
    public decimal TotalAmount { get; set; }

    public DateTimeOffset? ReservationExpiresAt { get; private set; }
    public DateTimeOffset? PaymentTimeoutAt { get; private set; }

    public int RetryCount { get; private set; }
    public string? LastError { get; private set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public void MoveToQuoted(string quoteId, DateTimeOffset expiresAt)
    {
        EnsureState(CheckoutSagaStatus.Started);
        QuoteId = quoteId;
        QuoteExpiresAt = expiresAt;
        Status = CheckoutSagaStatus.Quoted;
        Touch();
    }

    public void MoveToOrderCreated(string orderId, string currency, decimal totalAmount)
    {
        EnsureState(CheckoutSagaStatus.Quoted);
        OrderId = orderId;
        Currency = currency;
        TotalAmount = totalAmount;
        Status = CheckoutSagaStatus.OrderCreated;
        Touch();
    }

    public void MoveToReserved(DateTimeOffset reservationExpiresAt)
    {
        EnsureState(CheckoutSagaStatus.OrderCreated);
        ReservationExpiresAt = reservationExpiresAt;
        Status = CheckoutSagaStatus.Reserved;
        Touch();
    }

    public void MoveToPaymentPending(
        string paymentProvider,
        string paymentIntentId,
        DateTimeOffset paymentTimeoutAt
    )
    {
        EnsureState(CheckoutSagaStatus.Reserved);
        PaymentProvider = paymentProvider;
        PaymentIntentId = paymentIntentId;
        PaymentTimeoutAt = paymentTimeoutAt;
        Status = CheckoutSagaStatus.PaymentPending;
        Touch();
    }

    public void MarkPaid()
    {
        EnsureState(CheckoutSagaStatus.PaymentPending);
        Status = CheckoutSagaStatus.Paid;
        LastError = null;
        Touch();
    }

    public void MarkPaymentFailed(string reason)
    {
        if (Status != CheckoutSagaStatus.PaymentPending && Status != CheckoutSagaStatus.Reserved)
            throw new InvalidOperationException("Payment can only fail from pending or reserved state");
        Status = CheckoutSagaStatus.Failed;
        LastError = reason;
        Touch();
    }

    public void MarkExpired(string reason)
    {
        if (Status == CheckoutSagaStatus.Paid)
            throw new InvalidOperationException("Cannot expire a paid saga");
        Status = CheckoutSagaStatus.Expired;
        LastError = reason;
        Touch();
    }

    public void IncrementRetry(string? lastError)
    {
        RetryCount++;
        LastError = lastError;
        Touch();
    }

    private void EnsureState(CheckoutSagaStatus expected)
    {
        if (Status != expected)
            throw new InvalidOperationException($"Invalid transition from {Status} expected {expected}");
    }

    private void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public class ProcessedWebhookEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Provider { get; set; } = default!;
    public string EventId { get; set; } = default!;
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
}


