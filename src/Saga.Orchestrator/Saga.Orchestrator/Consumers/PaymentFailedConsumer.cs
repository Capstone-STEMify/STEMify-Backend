using EventBus.Messages.Payment;
using MassTransit;
using Saga.Orchestrator.Domain;
using Saga.Orchestrator.Infrastructure.Repositories;
using Saga.Orchestrator.Services;

namespace Saga.Orchestrator.Consumers;

/// <summary>
/// Consumer for payment failed events from payment service
/// </summary>
public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
{
    private readonly ICheckoutSagaRepository _repo;
    private readonly ICheckoutSagaOrchestrator _orchestrator;
    private readonly ILogger<PaymentFailedConsumer> _logger;

    public PaymentFailedConsumer(
        ICheckoutSagaRepository repo,
        ICheckoutSagaOrchestrator orchestrator,
        ILogger<PaymentFailedConsumer> logger)
    {
        _repo = repo;
        _orchestrator = orchestrator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
    {
        var message = context.Message;
        var ct = context.CancellationToken;

        _logger.LogInformation(
            "Received PaymentFailedEvent for order {OrderId}, Reason={FailureReason}",
            message.OrderId,
            message.FailureReason);

        try
        {
            // Find saga by order ID
            var saga = await _repo.FindByOrderIdAsync(message.OrderId, ct);
            if (saga == null)
            {
                _logger.LogWarning(
                    "Saga not found for order {OrderNumber}. Event will be discarded.",
                    message.OrderNumber);
                return;
            }

            // Check if already in failed/compensated state
            if (saga.Status == CheckoutSagaStatus.Failed ||
                saga.Status == CheckoutSagaStatus.Compensated ||
                saga.Status == CheckoutSagaStatus.Expired)
            {
                _logger.LogInformation(
                    "Saga {SagaId} already in terminal state {Status}. Ignoring duplicate event.",
                    saga.Id,
                    saga.Status);
                return;
            }

            // Process payment failure via orchestrator
            var result = await _orchestrator.HandlePaymentFailedAsync(
                saga.PaymentIntentId ?? 0,
                message.FailureReason ?? "payment_failed",
                ct);

            if (result)
            {
                _logger.LogInformation(
                    "Payment failure processed and compensation started for saga {SagaId}. Order {OrderNumber}",
                    saga.Id,
                    message.OrderNumber);

                // Publish event to notify other services
                await context.Publish(new CheckoutFailedEvent
                {
                    SagaId = saga.Id,
                    OrderId = saga.OrderId,
                    UserId = saga.UserId,
                    FailureReason = message.FailureReason ?? "Payment failed",
                    FailedAt = DateTimeOffset.UtcNow
                }, ct);
            }
            else
            {
                _logger.LogError(
                    "Failed to process payment failure for saga {SagaId}. Order {OrderNumber}",
                    saga.Id,
                    message.OrderNumber);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing payment failure for order {OrderNumber}",
                message.OrderNumber);
            throw;
        }
    }
}