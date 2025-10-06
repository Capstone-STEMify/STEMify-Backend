using Infrastructure.Idempotency;
using Microsoft.AspNetCore.Mvc;
using Saga.Orchestrator.Domain;
using Saga.Orchestrator.Infrastructure.Repositories;
using Shared.DTOs.Checkout;

namespace Saga.Orchestrator.Controllers;

[ApiController]
[Route("checkout")]
public class CheckoutController : ControllerBase
{
    private readonly IIdempotencyService _idempotency;
    private readonly ICheckoutSagaRepository _repo;
    private readonly IHttpClientFactory _httpClientFactory;

    public CheckoutController(IIdempotencyService idempotency, ICheckoutSagaRepository repo, IHttpClientFactory httpClientFactory)
    {
        _idempotency = idempotency;
        _repo = repo;
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost("start")]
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
    public async Task<ActionResult<CheckoutConfirmResponse>> Confirm(
        [FromBody] CheckoutConfirmRequest request,
        CancellationToken ct
    )
    {
        // TODO: Use quoteId to create Order, soft-reserve inventory, create payment intent
        var saga = await _repo.FindByQuoteIdAsync(request.QuoteId, ct);
        if (saga is null) return NotFound();
        // TODO: call OrderService to create order
        var orderId = Guid.NewGuid().ToString("N");
        saga.MoveToOrderCreated(orderId, saga.Currency, 115000);
        // TODO: call ProductService to reserve inventory (TTL)
        saga.MoveToReserved(DateTimeOffset.UtcNow.AddMinutes(15));
        // TODO: call PaymentService to create intent (PayOS)
        var intentId = Guid.NewGuid().ToString("N");
        saga.MoveToPaymentPending("payos", intentId, DateTimeOffset.UtcNow.AddMinutes(15));
        await _repo.SaveChangesAsync(ct);

        var response = new CheckoutConfirmResponse(
            OrderId: orderId,
            PaymentIntentId: intentId,
            ClientSecret: null,
            RedirectUrl: "https://payos.dev/redirect/mock"
        );
        return Created($"/checkout/{orderId}/status", response);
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


