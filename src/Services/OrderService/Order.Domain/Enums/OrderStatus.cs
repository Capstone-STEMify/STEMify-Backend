namespace Order.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 1,
        Confirmed = 2,
        Processing = 3,
        Shipped = 4,
        Delivered = 5,
        Completed = 6,
        Canceled = 7,
        Returned = 8,
    }
}
