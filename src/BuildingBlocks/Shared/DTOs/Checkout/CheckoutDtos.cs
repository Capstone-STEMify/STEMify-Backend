namespace Shared.DTOs.Checkout;

public record CheckoutStartRequest(
    string CartId,
    string UserId,
    string ShippingMethod,
    string Address,
    string? Coupon,
    string PaymentProvider
);

public record MoneyDto(string Currency, decimal Amount);

public record QuoteTotalsDto(
    MoneyDto Subtotal,
    MoneyDto Shipping,
    MoneyDto Tax,
    MoneyDto Discount,
    MoneyDto Total
);

public record CheckoutStartResponse(
    string QuoteId,
    QuoteTotalsDto Totals,
    DateTimeOffset ExpiresAt
);

public record CheckoutConfirmRequest(string QuoteId);

public record CheckoutConfirmResponse(
    string OrderId,
    string PaymentIntentId,
    string? ClientSecret,
    string? RedirectUrl
);

public record CheckoutStatusResponse(
    string OrderId,
    string Status,
    string? LastError,
    string PaymentProvider,
    string? RedirectUrl
);


