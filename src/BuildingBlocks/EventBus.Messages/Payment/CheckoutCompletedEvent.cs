namespace EventBus.Messages.Payment
{
    /// <summary>
    /// Event published when checkout completes successfully
    /// </summary>
    public record CheckoutCompletedEvent
    {
        public Guid SagaId { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = default!;
        public DateTimeOffset CompletedAt { get; set; }
    }
}
