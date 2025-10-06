using Infrastructure.Idempotency;
using Microsoft.AspNetCore.Mvc;
using Saga.Orchestrator.Domain;
using Saga.Orchestrator.Infrastructure.Repositories;
using Shared.DTOs.Checkout;
using Saga.Orchestrator.Infrastructure.Filters;
using System.Net.Http.Json;
using Infrastructure.Resilience;
using System.Text.Json;

namespace Saga.Orchestrator.Controllers;

[ApiController]
[Route("checkout")]
public class CheckoutController : ControllerBase
{
    private readonly IIdempotencyService _idempotency;
    private readonly ICheckoutSagaRepository _repo;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IPollyResilienceService _resilience;

    public CheckoutController(IIdempotencyService idempotency, ICheckoutSagaRepository repo, IHttpClientFactory httpClientFactory, IPollyResilienceService resilience)
    {
        _idempotency = idempotency;
        _repo = repo;
        _httpClientFactory = httpClientFactory;
        _resilience = resilience;
    }

    [HttpPost("start")]
    [ServiceFilter(typeof(IdempotencyFilter))]
    public async Task<ActionResult<CheckoutStartResponse>> Start(
        [FromBody] CheckoutStartRequest request,
        CancellationToken ct
    )
    {
        // TODO: Idempotency for start (scope: checkout-start:{userId})
        // For now, create a saga record and return a mock quote
        var saga = new CheckoutSaga
        {
            UserId = request.UserId,
            CartId = request.CartId,
        };
        var quoteId = Guid.NewGuid().ToString("N");
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(10);
        saga.MoveToQuoted(quoteId, expiresAt);
        await _repo.AddAsync(saga, ct);
        await _repo.SaveChangesAsync(ct);

        var response = new CheckoutStartResponse(
            QuoteId: quoteId,
            Totals: new QuoteTotalsDto(
                new MoneyDto("VND", 100000),
                new MoneyDto("VND", 15000),
                new MoneyDto("VND", 0),
                new MoneyDto("VND", 0),
                new MoneyDto("VND", 115000)
            ),
            ExpiresAt: expiresAt
        );
        return Ok(response);
    }

    [HttpPost("confirm")]
    [ServiceFilter(typeof(IdempotencyFilter))]
    public async Task<ActionResult<CheckoutConfirmResponse>> Confirm(
        [FromBody] CheckoutConfirmRequest request,
        CancellationToken ct
    )
    {
        // TODO: Use quoteId to create Order, soft-reserve inventory, create payment intent
        var saga = await _repo.FindByQuoteIdAsync(request.QuoteId, ct);
        if (saga is null) return NotFound();
        // Create order from quote
        var orderClient = _httpClientFactory.CreateClient("order");
        var orderBody = await _resilience.ExecuteAsync(async token =>
        {
            var orderRes = await orderClient.PostAsJsonAsync("/orders", new CreateOrderFromQuoteRequest(request.QuoteId), token);
            orderRes.EnsureSuccessStatusCode();
            return await orderRes.Content.ReadFromJsonAsync<CreateOrderFromQuoteResponse>(cancellationToken: token);
        }, "order-create", ct);
        if (orderBody is null) return Problem("Invalid order response");
        saga.MoveToOrderCreated(orderBody.OrderId, orderBody.Currency, orderBody.TotalAmount);

        // Reserve inventory: retrieve cart items from CartService and map to reservation items
        var cartClient = _httpClientFactory.CreateClient("cart");
        var cartItems = await _resilience.ExecuteAsync(async token =>
        {
            var res = await cartClient.GetAsync($"/api/carts?userId={saga.UserId}", token);
            res.EnsureSuccessStatusCode();
            var doc = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: token);
            if (doc.TryGetProperty("items", out var itemsEl) && itemsEl.ValueKind == JsonValueKind.Array)
            {
                return itemsEl.EnumerateArray()
                    .Select(el => new InventoryReservationItem(
                        $"SKU-{el.GetProperty("productId").GetInt32()}",
                        el.GetProperty("quantity").GetInt32()))
                    .ToArray();
            }
            return Array.Empty<InventoryReservationItem>();
        }, "cart-fetch", ct);
        var reservationItems = cartItems;
        if (reservationItems.Length == 0)
            reservationItems = new[] { new InventoryReservationItem("SKU-EMPTY", 1) };

        var productClient = _httpClientFactory.CreateClient("product");
        var reserveReq = new InventoryReserveRequest(orderBody.OrderId, reservationItems, 15 * 60);
        var reserveBody = await _resilience.ExecuteAsync(async token =>
        {
            var reserveRes = await productClient.PostAsJsonAsync("/inventory/reservations", reserveReq, token);
            reserveRes.EnsureSuccessStatusCode();
            return await reserveRes.Content.ReadFromJsonAsync<InventoryReserveResponse>(cancellationToken: token);
        }, "inventory-reserve", ct);
        if (reserveBody is null || !reserveBody.Reserved)
        {
            // TODO: optionally cancel order
            return Conflict(new { message = reserveBody?.Message ?? "Reservation failed" });
        }
        saga.MoveToReserved(DateTimeOffset.UtcNow.AddMinutes(15));

        // Create payment via PaymentService (PayOS-first)
        var paymentClient = _httpClientFactory.CreateClient("payment");
        var paymentCreatePayload = new
        {
            orderId = int.TryParse(orderBody.OrderId, out var oid) ? oid : 0,
            buyerId = Guid.Empty, // TODO: pass real user id if needed
            orderNumber = orderBody.OrderId,
            amount = orderBody.TotalAmount,
            currency = orderBody.Currency,
            provider = "PayOS",
            method = "Card",
            returnUrl = "https://example.com/payment/return",
            cancelUrl = "https://example.com/payment/cancel",
            metadata = new Dictionary<string, string> { { "sagaOrderId", orderBody.OrderId } }
        };
        var paymentBody = await _resilience.ExecuteAsync(async token =>
        {
            var paymentRes = await paymentClient.PostAsJsonAsync("/api/payments", paymentCreatePayload, token);
            paymentRes.EnsureSuccessStatusCode();
            return await paymentRes.Content.ReadFromJsonAsync<dynamic>(cancellationToken: token);
        }, "payment-create", ct);
        var paymentId = paymentBody?.paymentId?.ToString() ?? Guid.NewGuid().ToString("N");
        var redirectUrl = paymentBody?.paymentUrl?.ToString();
        saga.MoveToPaymentPending("payos", paymentId, DateTimeOffset.UtcNow.AddMinutes(15));
        await _repo.SaveChangesAsync(ct);

        var response = new CheckoutConfirmResponse(
            OrderId: orderBody.OrderId,
            PaymentIntentId: paymentId,
            ClientSecret: null,
            RedirectUrl: redirectUrl
        );
        return Created($"/checkout/{orderBody.OrderId}/status", response);
    }

    [HttpGet("{orderId}/status")]
    public async Task<ActionResult<CheckoutStatusResponse>> GetStatus(
        [FromRoute] string orderId,
        CancellationToken ct
    )
    {
        var saga = await _repo.FindByOrderIdAsync(orderId, ct);
        if (saga is null) return NotFound();
        var response = new CheckoutStatusResponse(
            OrderId: orderId,
            Status: saga.Status.ToString().ToUpperInvariant(),
            LastError: saga.LastError,
            PaymentProvider: saga.PaymentProvider ?? "",
            RedirectUrl: saga.Status == CheckoutSagaStatus.PaymentPending ? "https://payos.dev/redirect/mock" : null
        );
        return Ok(response);
    }
}


