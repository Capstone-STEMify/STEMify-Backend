namespace Shared.DTOs.Checkout;

public record CheckoutStartRequest(
    int CartId,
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
    int OrderId,
    string PaymentIntentId,
    string? ClientSecret,
    string? RedirectUrl,
    string? PaymentUrl
);

public record CheckoutStatusResponse(
    int? OrderId,
    string Status,
    string? LastError,
    string PaymentProvider,
    decimal? TotalAmount,
    string? Currency
);


