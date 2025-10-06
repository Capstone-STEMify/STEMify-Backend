namespace Shared.DTOs.Checkout;

// Order service
public record CreateOrderFromQuoteRequest(string QuoteId);
public record CreateOrderFromQuoteResponse(string OrderId, string Currency, decimal TotalAmount);
public record MarkOrderPaidRequest(string? PaymentReference);
public record MarkOrderPaymentFailedRequest(string Reason);

// Product (Inventory) service
public record InventoryReservationItem(string Sku, int Quantity);
public record InventoryReserveRequest(string OrderId, InventoryReservationItem[] Items, int TtlSeconds);
public record InventoryReserveResponse(bool Reserved, string? Message);

// Payment service
public record CreatePaymentIntentRequest(string OrderId, decimal Total, string Currency, string Provider, string IdempotencyKey);
public record CreatePaymentIntentResponse(string PaymentIntentId, string? ClientSecret, string? RedirectUrl);


