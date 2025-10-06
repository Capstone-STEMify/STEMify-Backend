using EventBus.Messages.Payment;
using MassTransit;
using Saga.Orchestrator.Infrastructure.Repositories;
using System.Net.Http.Json;

namespace Saga.Orchestrator.Consumers;

public class PaymentCompletedConsumer : IConsumer<PaymentCompletedEvent>
{
    private readonly ICheckoutSagaRepository _repo;
    private readonly IHttpClientFactory _httpClientFactory;

    public PaymentCompletedConsumer(ICheckoutSagaRepository repo, IHttpClientFactory httpClientFactory)
    {
        _repo = repo;
        _httpClientFactory = httpClientFactory;
    }

    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var message = context.Message;
        var orderId = message.OrderNumber; // use order number as string order id in saga
        var saga = await _repo.FindByOrderIdAsync(orderId, context.CancellationToken);
        if (saga is null) return;

        var orderClient = _httpClientFactory.CreateClient("order");
        await orderClient.PostAsJsonAsync($"/orders/{saga.OrderId}:mark-paid", new Shared.DTOs.Checkout.MarkOrderPaidRequest(message.ProviderTransactionId), context.CancellationToken);
        var productClient = _httpClientFactory.CreateClient("product");
        await productClient.PostAsync($"/inventory/reservations/{saga.OrderId}:confirm", null, context.CancellationToken);
        saga.MarkPaid();
        await _repo.SaveChangesAsync(context.CancellationToken);
    }
}

public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
{
    private readonly ICheckoutSagaRepository _repo;
    private readonly IHttpClientFactory _httpClientFactory;

    public PaymentFailedConsumer(ICheckoutSagaRepository repo, IHttpClientFactory httpClientFactory)
    {
        _repo = repo;
        _httpClientFactory = httpClientFactory;
    }

    public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
    {
        var message = context.Message;
        var orderId = message.OrderNumber;
        var saga = await _repo.FindByOrderIdAsync(orderId, context.CancellationToken);
        if (saga is null) return;

        var productClient = _httpClientFactory.CreateClient("product");
        await productClient.PostAsync($"/inventory/reservations/{saga.OrderId}:release", null, context.CancellationToken);
        var orderClient = _httpClientFactory.CreateClient("order");
        await orderClient.PostAsJsonAsync($"/orders/{saga.OrderId}:mark-payment-failed", new Shared.DTOs.Checkout.MarkOrderPaymentFailedRequest(message.FailureReason), context.CancellationToken);
        saga.MarkPaymentFailed(message.FailureReason);
        await _repo.SaveChangesAsync(context.CancellationToken);
    }
}


