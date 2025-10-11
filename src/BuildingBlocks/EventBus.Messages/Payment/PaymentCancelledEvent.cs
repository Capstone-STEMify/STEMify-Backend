namespace EventBus.Messages.Payment
{
    public class PaymentCancelledEvent : IntegrationEvent
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public Guid BuyerId { get; set; }
        public string CancellationReason { get; set; } = string.Empty;
        public string PaymentProvider { get; set; } = string.Empty;
        public DateTime CancelledAt { get; set; }
    }
}
