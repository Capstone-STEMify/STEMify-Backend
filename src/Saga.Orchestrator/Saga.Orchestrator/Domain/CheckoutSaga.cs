namespace Saga.Orchestrator.Domain;

public enum CheckoutSagaStatus
{
    Started = 0,
    Quoted = 1,
    OrderCreated = 2,
    Reserved = 3,
    PaymentPending = 4,
    Completed = 5,
    Failed = 6,
    Expired = 7,
    Compensating = 8,
    Compensated = 9
}

public class CheckoutSaga
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string SagaKey { get; private set; } = Guid.NewGuid().ToString("N");

    public CheckoutSagaStatus Status { get; private set; } = CheckoutSagaStatus.Started;

    public string UserId { get; set; } = default!;
    public int CartId { get; set; } = default!;

    public string? QuoteId { get; private set; }
    public DateTimeOffset? QuoteExpiresAt { get; private set; }

    public int? OrderId { get; private set; }
    public string? OrderNumber { get; private set; }
    public string Currency { get; private set; } = "VND";
    public decimal TotalAmount { get; private set; }

    public int? ReservationId { get; private set; }
    public DateTimeOffset? ReservationExpiresAt { get; private set; }

    public string? PaymentProvider { get; private set; }
    public string? PaymentUrl { get; private set; }
    public int? PaymentIntentId { get; private set; }
    public DateTimeOffset? PaymentTimeoutAt { get; private set; }

    public int RetryCount { get; private set; }
    public int MaxRetries { get; private set; } = 3;
    public string? LastError { get; private set; }

    // Compensation tracking
    public bool OrderCompensated { get; private set; }
    public bool ReservationCompensated { get; private set; }
    public bool PaymentCompensated { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Factory method
    public static CheckoutSaga Create(string userId, int cartId)
    {
        var saga = new CheckoutSaga
        {
            UserId = userId,
            CartId = cartId,
            SagaKey = $"checkout:{userId}:{cartId}:{Guid.NewGuid():N}"
        };
        return saga;
    }

    public static CheckoutSaga Create(string userId, int cartId, string provider)
    {
        var saga = new CheckoutSaga
        {
            UserId = userId,
            CartId = cartId,
            PaymentProvider = provider,
            SagaKey = $"checkout:{userId}:{cartId}:{Guid.NewGuid():N}"
        };
        return saga;
    }

    // State transitions
    public void MoveToQuoted(string quoteId, DateTimeOffset expiresAt)
    {
        EnsureState(CheckoutSagaStatus.Started);
        QuoteId = quoteId;
        QuoteExpiresAt = expiresAt;
        Status = CheckoutSagaStatus.Quoted;
        Touch();
    }

    public void MoveToOrderCreated(int orderId, decimal totalAmount, string orderNumber)
    {
        EnsureState(CheckoutSagaStatus.Quoted);
        OrderId = orderId;
        OrderNumber = orderNumber;
        TotalAmount = totalAmount;
        Status = CheckoutSagaStatus.OrderCreated;
        Touch();
    }

    public void MoveToReserved(int reservationId, DateTimeOffset reservationExpiresAt)
    {
        EnsureState(CheckoutSagaStatus.OrderCreated);
        ReservationId = reservationId;
        ReservationExpiresAt = reservationExpiresAt;
        Status = CheckoutSagaStatus.Reserved;
        Touch();
    }

    // Overload for backward compatibility
    public void MoveToReserved(DateTimeOffset reservationExpiresAt)
    {
        EnsureState(CheckoutSagaStatus.OrderCreated);
        ReservationId = OrderId; // Use OrderId as reservation ID
        ReservationExpiresAt = reservationExpiresAt;
        Status = CheckoutSagaStatus.Reserved;
        Touch();
    }

    public void MoveToPaymentPending(
        string paymentUrl,
        int paymentIntentId,
        DateTimeOffset paymentTimeoutAt)
    {
        EnsureState(CheckoutSagaStatus.Reserved);
        PaymentUrl = paymentUrl;
        PaymentIntentId = paymentIntentId;
        PaymentTimeoutAt = paymentTimeoutAt;
        Status = CheckoutSagaStatus.PaymentPending;
        Touch();
    }

    public void MarkCompleted()
    {
        EnsureState(CheckoutSagaStatus.PaymentPending);
        Status = CheckoutSagaStatus.Completed;
        LastError = null;
        Touch();
    }

    public void MarkPaid()
    {
        if (Status != CheckoutSagaStatus.PaymentPending)
            throw new InvalidOperationException($"Cannot mark paid from status {Status}");

        Status = CheckoutSagaStatus.Completed;
        LastError = null;
        Touch();
    }

    public void StartCompensation(string reason)
    {
        if (Status == CheckoutSagaStatus.Completed)
            throw new InvalidOperationException("Cannot compensate a completed saga");

        Status = CheckoutSagaStatus.Compensating;
        LastError = reason;
        Touch();
    }

    public void MarkPaymentCompensated()
    {
        PaymentCompensated = true;
        Touch();
    }

    public void MarkReservationCompensated()
    {
        ReservationCompensated = true;
        Touch();
    }

    public void MarkOrderCompensated()
    {
        OrderCompensated = true;
        Touch();
    }

    public void CompleteCompensation()
    {
        if (Status != CheckoutSagaStatus.Compensating)
            throw new InvalidOperationException("Not in compensating state");

        Status = CheckoutSagaStatus.Compensated;
        Touch();
    }

    public void MarkFailed(string reason)
    {
        Status = CheckoutSagaStatus.Failed;
        LastError = reason;
        Touch();
    }

    public void MarkPaymentFailed(string reason)
    {
        if (Status == CheckoutSagaStatus.Completed)
            throw new InvalidOperationException("Cannot mark payment failed on completed saga");

        Status = CheckoutSagaStatus.Failed;
        LastError = reason;
        Touch();
    }

    public void MarkExpired(string reason)
    {
        if (Status == CheckoutSagaStatus.Completed)
            throw new InvalidOperationException("Cannot expire a completed saga");

        Status = CheckoutSagaStatus.Expired;
        LastError = reason;
        Touch();
    }

    public void IncrementRetry(string? error = null)
    {
        RetryCount++;
        if (error != null)
            LastError = error;
        Touch();
    }

    public bool CanRetry() => RetryCount < MaxRetries;

    public bool NeedsCompensation() =>
        Status == CheckoutSagaStatus.Compensating &&
        ((!ReservationCompensated && ReservationId != null) ||
         (!OrderCompensated && OrderId != null) ||
         (!PaymentCompensated && PaymentIntentId != null));

    private void EnsureState(CheckoutSagaStatus expected)
    {
        if (Status != expected)
            throw new InvalidOperationException(
                $"Invalid transition from {Status}, expected {expected}");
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

public class SagaOutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SagaId { get; set; }
    public string MessageType { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public bool Processed { get; set; }
    public int RetryCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAt { get; set; }
}