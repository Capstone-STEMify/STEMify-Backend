namespace EventBus.Messages.Payment
{
    public record InventoryReservationFailedEvent(
        int OrderId,
        string Reason
    );
}
