namespace EventBus.Messages.Payment
{
    public class OrderCancelledEvent : IntegrationEvent
    {
        public int OrderId { get; set; }
        public Guid BuyerId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
