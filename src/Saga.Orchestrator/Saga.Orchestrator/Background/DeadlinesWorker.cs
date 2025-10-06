using Microsoft.Extensions.Hosting;
using Saga.Orchestrator.Infrastructure.Repositories;
using Saga.Orchestrator.Domain;
using System.Net.Http.Json;

namespace Saga.Orchestrator.Background;

public class DeadlinesWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(30);

    public DeadlinesWorker(IServiceProvider serviceProvider, IHttpClientFactory httpClientFactory)
    {
        _serviceProvider = serviceProvider;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ICheckoutSagaRepository>();
                var now = DateTimeOffset.UtcNow;

                // Quote expiry
                var quotes = await repo.ListDueForQuoteExpiryAsync(now, stoppingToken);
                foreach (var s in quotes)
                {
                    s.MarkExpired("quote_expired");
                }
                if (quotes.Count > 0) await repo.SaveChangesAsync(stoppingToken);

                // Reservation expiry
                var reservations = await repo.ListDueForReservationExpiryAsync(now, stoppingToken);
                foreach (var s in reservations)
                {
                    // Release inventory
                    var productClient = _httpClientFactory.CreateClient("product");
                    await productClient.PostAsync($"/inventory/reservations/{s.OrderId}:release", null, stoppingToken);
                    s.MarkExpired("reservation_expired");
                }
                if (reservations.Count > 0) await repo.SaveChangesAsync(stoppingToken);

                // Payment timeout
                var payments = await repo.ListDueForPaymentTimeoutAsync(now, stoppingToken);
                foreach (var s in payments)
                {
                    var productClient = _httpClientFactory.CreateClient("product");
                    await productClient.PostAsync($"/inventory/reservations/{s.OrderId}:release", null, stoppingToken);
                    var orderClient = _httpClientFactory.CreateClient("order");
                    await orderClient.PostAsJsonAsync($"/orders/{s.OrderId}:mark-payment-failed", new Shared.DTOs.Checkout.MarkOrderPaymentFailedRequest("payment_timeout"), stoppingToken);
                    s.MarkExpired("payment_timeout");
                }
                if (payments.Count > 0) await repo.SaveChangesAsync(stoppingToken);
            }
            catch
            {
                // swallow and continue; add logging if needed
            }

            try
            {
                await Task.Delay(_interval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // ignore
            }
        }
    }
}



