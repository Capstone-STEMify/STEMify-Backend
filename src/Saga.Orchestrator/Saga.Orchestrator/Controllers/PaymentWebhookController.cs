using Microsoft.AspNetCore.Mvc;
using Saga.Orchestrator.Domain;
using Saga.Orchestrator.Infrastructure.Repositories;

namespace Saga.Orchestrator.Controllers;

[ApiController]
[Route("webhooks/payment/{provider}")]
public class PaymentWebhookController : ControllerBase
{
    private readonly ICheckoutSagaRepository _repo;

    public PaymentWebhookController(ICheckoutSagaRepository repo)
    {
        _repo = repo;
    }

    public record PayWebhook(string EventId, string PaymentIntentId, string Status, string? FailureReason);

    [HttpPost]
    public async Task<IActionResult> Handle([FromRoute] string provider, [FromBody] PayWebhook body, CancellationToken ct)
    {
        // TODO: Verify signature (provider-specific). For now assume verified.
        // Deduplicate
        var added = await _repo.TryAddProcessedEventAsync(provider, body.EventId, ct);
        if (!added) return Ok();

        var saga = await _repo.FindByPaymentIntentIdAsync(body.PaymentIntentId, ct);
        if (saga is null) return NotFound();

        if (string.Equals(body.Status, "succeeded", StringComparison.OrdinalIgnoreCase)
            || string.Equals(body.Status, "authorized", StringComparison.OrdinalIgnoreCase))
        {
            // TODO: Call Order.MarkPaid and Inventory.Confirm
            saga.MarkPaid();
        }
        else if (string.Equals(body.Status, "failed", StringComparison.OrdinalIgnoreCase)
            || string.Equals(body.Status, "expired", StringComparison.OrdinalIgnoreCase))
        {
            // TODO: Call Inventory.Release and Order.MarkPaymentFailed
            saga.MarkPaymentFailed(body.FailureReason ?? "payment_failed");
        }

        await _repo.SaveChangesAsync(ct);
        return Ok();
    }
}


