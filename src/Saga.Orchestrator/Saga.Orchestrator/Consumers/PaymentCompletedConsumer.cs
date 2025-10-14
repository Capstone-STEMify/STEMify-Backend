using EventBus.Messages.Payment;
using MassTransit;
using Saga.Orchestrator.Domain;
using Saga.Orchestrator.Infrastructure.Repositories;
using Saga.Orchestrator.Services;

namespace Saga.Orchestrator.Consumers;

/// <summary>
/// Consumer for payment completed events from payment service
/// </summary>
public class PaymentCompletedConsumer : IConsumer<PaymentCompletedEvent>
{
    private readonly ICheckoutSagaRepository _repo;
    private readonly ICheckoutSagaOrchestrator _orchestrator;
    private readonly ILogger<PaymentCompletedConsumer> _logger;

    public PaymentCompletedConsumer(
        ICheckoutSagaRepository repo,
        ICheckoutSagaOrchestrator orchestrator,
        ILogger<PaymentCompletedConsumer> logger)
    {
        _repo = repo;
        _orchestrator = orchestrator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var message = context.Message;
        var ct = context.CancellationToken;

        _logger.LogInformation(
            "Received PaymentCompletedEvent for order {OrderId}, PaymentId={PaymentId}",
            message.OrderId,
            message.PaymentId);

        try
        {
            // Find saga by order ID
            var saga = await _repo.FindByOrderIdAsync(message.OrderId, ct);
            if (saga == null)
            {
                _logger.LogWarning(
                    "Saga not found for order {OrderId}. Event will be discarded.",
                    message.OrderId);
                return;
            }

            // Check if already in completed state
            if (saga.Status == CheckoutSagaStatus.Completed)
            {
                _logger.LogInformation(
                    "Saga {SagaId} already completed. Ignoring duplicate event.",
                    saga.Id);
                return;
            }

            // Only process if in PaymentPending state
            if (saga.Status != CheckoutSagaStatus.PaymentPending)
            {
                _logger.LogWarning(
                    "Saga {SagaId} is in unexpected state {Status} for payment completion. Expected PaymentPending.",
                    saga.Id,
                    saga.Status);
                return;
            }

            // Process payment completion via orchestrator
            var result = await _orchestrator.HandlePaymentCompletedAsync(
                saga.PaymentIntentId!.Value,
                message.ProviderTransactionId ?? message.PaymentId.ToString(),
                ct);

            if (result)
            {
                _logger.LogInformation(
                    "Payment completed successfully for saga {SagaId}. Order {OrderNumber} is now complete.",
                    saga.Id,
                    message.OrderNumber);

                // Publish event to notify other services
                await context.Publish(new CheckoutCompletedEvent
                {
                    SagaId = saga.Id,
                    OrderId = saga.OrderId!.Value,
                    UserId = saga.UserId,
                    TotalAmount = saga.TotalAmount,
                    Currency = saga.Currency,
                    CompletedAt = DateTimeOffset.UtcNow
                }, ct);
            }
            else
            {
                _logger.LogError(
                    "Failed to complete payment for saga {SagaId}. Order {OrderNumber}",
                    saga.Id,
                    message.OrderNumber);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing payment completion for order {OrderNumber}",
                message.OrderNumber);
            throw;
        }
    }
}