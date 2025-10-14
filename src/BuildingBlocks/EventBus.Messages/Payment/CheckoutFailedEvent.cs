namespace EventBus.Messages.Payment
{
    /// <summary>
    /// Event published when checkout fails
    /// </summary>
    public record CheckoutFailedEvent
    {
        public Guid SagaId { get; set; }
        public int? OrderId { get; set; }
        public string UserId { get; set; } = default!;
        public string FailureReason { get; set; } = default!;
        public DateTimeOffset FailedAt { get; set; }
    }
}
