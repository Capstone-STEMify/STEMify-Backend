namespace EventBus.Messages.Payment
{
    public record InventoryReservedEvent(
        int OrderId,
        int ReservationId,
        DateTimeOffset ExpiresAt
    );
}
