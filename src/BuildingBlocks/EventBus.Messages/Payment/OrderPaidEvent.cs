namespace EventBus.Messages.Payment
{
    public class OrderPaidEvent : IntegrationEvent
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public Guid BuyerId { get; set; }
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
