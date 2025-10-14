using Microsoft.AspNetCore.Mvc;
using Saga.Orchestrator.Infrastructure.Repositories;
using Saga.Orchestrator.Services;
using Shared.DTOs.Checkout;

namespace Saga.Orchestrator.Controllers;

[ApiController]
[Route("api/checkout")]
public class CheckoutController : ControllerBase
{
    private readonly ICheckoutSagaOrchestrator _orchestrator;
    private readonly ICheckoutSagaRepository _repo;
    private readonly ILogger<CheckoutController> _logger;

    public CheckoutController(
        ICheckoutSagaOrchestrator orchestrator,
        ICheckoutSagaRepository repo,
        ILogger<CheckoutController> logger)
    {
        _orchestrator = orchestrator;
        _repo = repo;
        _logger = logger;
    }

    /// <summary>
    /// Start a checkout process for a user's cart
    /// </summary>
    [HttpPost("start")]
    [ProducesResponseType(typeof(CheckoutStartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CheckoutStartResponse>> Start(
        [FromBody] CheckoutStartRequest request,
        CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.UserId) || request.CartId <= 0)
            {
                _logger.LogWarning("Invalid checkout start request: UserId={UserId}, CartId={CartId}",
                    request.UserId, request.CartId);
                return BadRequest(new { error = "Invalid user or cart" });
            }

            _logger.LogInformation("Starting checkout for user {UserId}, cart {CartId}",
                request.UserId, request.CartId);

            var saga = await _orchestrator.StartCheckoutAsync(request.UserId, request.CartId, request.PaymentProvider, ct);

            var response = new CheckoutStartResponse(
                QuoteId: saga.QuoteId!,
                Totals: null,
                ExpiresAt: saga.QuoteExpiresAt!.Value
            );

            _logger.LogInformation("Checkout started successfully. SagaId={SagaId}, QuoteId={QuoteId}",
                saga.Id, saga.QuoteId);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start checkout for user {UserId}", request.UserId);
            return Problem("Failed to start checkout", statusCode: 500);
        }
    }

    /// <summary>
    /// Confirm checkout and proceed to payment
    /// Moves saga from Quoted → OrderCreated → Reserved → PaymentPending
    /// </summary>
    [HttpPost("confirm")]
    [ProducesResponseType(typeof(CheckoutConfirmResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CheckoutConfirmResponse>> Confirm(
        [FromBody] CheckoutConfirmRequest request,
        CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.QuoteId))
            {
                _logger.LogWarning("Confirm checkout request missing QuoteId");
                return BadRequest(new { error = "QuoteId is required" });
            }

            _logger.LogInformation("Confirming checkout for quote {QuoteId}", request.QuoteId);

            // Verify saga exists and get current state
            var existingSaga = await _repo.FindByQuoteIdAsync(request.QuoteId, ct);
            if (existingSaga == null)
            {
                _logger.LogWarning("Saga not found for quote {QuoteId}", request.QuoteId);
                return NotFound(new { error = "Quote not found" });
            }

            // Check if quote has expired
            if (existingSaga.QuoteExpiresAt < DateTimeOffset.UtcNow)
            {
                _logger.LogWarning("Quote {QuoteId} has expired", request.QuoteId);
                return BadRequest(new { error = "Quote has expired" });
            }

            // Execute checkout confirmation
            var success = await _orchestrator.ConfirmCheckoutAsync(request.QuoteId, ct);

            if (!success)
            {
                _logger.LogWarning("Failed to confirm checkout for quote {QuoteId}", request.QuoteId);
                return BadRequest(new { error = "Failed to confirm checkout" });
            }

            // Retrieve updated saga
            var saga = await _repo.FindByQuoteIdAsync(request.QuoteId, ct);
            if (saga == null)
            {
                _logger.LogError("Saga disappeared after confirmation: {QuoteId}", request.QuoteId);
                return StatusCode(500, new { error = "Internal error" });
            }

            var response = new CheckoutConfirmResponse(
                OrderId: saga.OrderId!.Value,
                PaymentIntentId: saga.PaymentIntentId?.ToString() ?? "",
                ClientSecret: null,
                RedirectUrl: "",
                PaymentUrl: saga.PaymentUrl ?? ""
            );

            _logger.LogInformation("Checkout confirmed successfully. SagaId={SagaId}, OrderId={OrderId}",
                saga.Id, saga.OrderId);

            return CreatedAtAction(nameof(GetStatus), new { orderId = saga.OrderId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error confirming checkout for quote {QuoteId}", request.QuoteId);
            return Problem("Failed to confirm checkout", statusCode: 500);
        }
    }

    /// <summary>
    /// Get checkout status by order ID
    /// </summary>
    [HttpGet("{orderId}/status")]
    [ProducesResponseType(typeof(CheckoutStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CheckoutStatusResponse>> GetStatus(
        [FromRoute] int orderId,
        CancellationToken ct)
    {
        try
        {
            var saga = await _repo.FindByOrderIdAsync(orderId, ct);
            if (saga == null)
            {
                _logger.LogWarning("Saga not found for order {OrderId}", orderId);
                return NotFound(new { error = "Order not found" });
            }

            var response = new CheckoutStatusResponse(
                OrderId: orderId,
                Status: saga.Status.ToString().ToUpperInvariant(),
                LastError: saga.LastError,
                PaymentProvider: saga.PaymentProvider ?? "",
                TotalAmount: saga.TotalAmount,
                Currency: saga.Currency
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting checkout status for order {OrderId}", orderId);
            return Problem("Failed to get checkout status", statusCode: 500);
        }
    }

    /// <summary>
    /// Get checkout status by quote ID
    /// </summary>
    [HttpGet("quote/{quoteId}/status")]
    [ProducesResponseType(typeof(CheckoutStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CheckoutStatusResponse>> GetStatusByQuote(
        [FromRoute] string quoteId,
        CancellationToken ct)
    {
        try
        {
            var saga = await _repo.FindByQuoteIdAsync(quoteId, ct);
            if (saga == null)
            {
                _logger.LogWarning("Saga not found for quote {QuoteId}", quoteId);
                return NotFound(new { error = "Quote not found" });
            }

            var response = new CheckoutStatusResponse(
                OrderId: saga.OrderId,
                Status: saga.Status.ToString().ToUpperInvariant(),
                LastError: saga.LastError,
                PaymentProvider: saga.PaymentProvider ?? "",
                TotalAmount: saga.TotalAmount,
                Currency: saga.Currency
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting checkout status for quote {QuoteId}", quoteId);
            return Problem("Failed to get checkout status", statusCode: 500);
        }
    }
}