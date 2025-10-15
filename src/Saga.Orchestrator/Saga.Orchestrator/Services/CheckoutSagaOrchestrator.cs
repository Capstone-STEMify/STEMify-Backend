using Saga.Orchestrator.Domain;
using Saga.Orchestrator.Infrastructure.Repositories;
using Shared.Protos.Order;
using Shared.Protos.Payment;
using Shared.Protos.Cart;
using Shared.Protos.Product;

namespace Saga.Orchestrator.Services;

public interface ICheckoutSagaOrchestrator
{
    Task<CheckoutSaga> StartCheckoutAsync(string userId, int cartId, string provider, CancellationToken ct);
    Task<bool> ConfirmCheckoutAsync(string quoteId, CancellationToken ct);
    Task<bool> HandlePaymentCompletedAsync(int paymentIntentId, string transactionId, CancellationToken ct);
    Task<bool> HandlePaymentFailedAsync(int paymentIntentId, string reason, CancellationToken ct);
    Task ProcessExpiredQuotesAsync(CancellationToken ct);
    Task ProcessExpiredReservationsAsync(CancellationToken ct);
    Task ProcessPaymentTimeoutsAsync(CancellationToken ct);
    Task ProcessPendingCompensationsAsync(CancellationToken ct);
}

public class CheckoutSagaOrchestrator : ICheckoutSagaOrchestrator
{
    private readonly ICheckoutSagaRepository _repo;
    private readonly IGrpcOrderClient _orderClient;
    private readonly IGrpcInventoryClient _inventoryClient;
    private readonly IGrpcPaymentClient _paymentClient;
    private readonly IGrpcCartClient _cartClient;
    private readonly ILogger<CheckoutSagaOrchestrator> _logger;
    private readonly IConfiguration _configuration;

    public CheckoutSagaOrchestrator(
        ICheckoutSagaRepository repo,
        IGrpcOrderClient orderClient,
        IGrpcInventoryClient inventoryClient,
        IGrpcPaymentClient paymentClient,
        IConfiguration configuration,
        IGrpcCartClient cartClient,
        ILogger<CheckoutSagaOrchestrator> logger)
    {
        _repo = repo;
        _orderClient = orderClient;
        _inventoryClient = inventoryClient;
        _paymentClient = paymentClient;
        _cartClient = cartClient;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<CheckoutSaga> StartCheckoutAsync(string userId, int cartId, string provider, CancellationToken ct)
    {
        var saga = CheckoutSaga.Create(userId, cartId, provider);

        try
        {
            // Generate quote
            var quoteId = Guid.NewGuid().ToString("N");
            var expiresAt = DateTimeOffset.UtcNow.AddMinutes(10);

            saga.MoveToQuoted(quoteId, expiresAt);

            await _repo.AddAsync(saga, ct);
            var saved = await _repo.TrySaveChangesAsync(ct);

            if (!saved)
                throw new InvalidOperationException("Failed to save saga due to concurrency conflict");

            _logger.LogInformation("Saga {SagaId} started for user {UserId}", saga.Id, userId);
            return saga;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start checkout saga for user {UserId}", userId);
            throw;
        }
    }

    public async Task<bool> ConfirmCheckoutAsync(string quoteId, CancellationToken ct)
    {
        var saga = await _repo.FindByQuoteIdAsync(quoteId, ct);
        if (saga == null)
        {
            _logger.LogWarning("Saga not found for quote {QuoteId}", quoteId);
            return false;
        }

        if (saga.Status != CheckoutSagaStatus.Quoted)
        {
            _logger.LogWarning("Saga {SagaId} is not in Quoted state: {Status}", saga.Id, saga.Status);
            return false;
        }

        try
        {
            // Step 1: Create Order
            var (orderId, totalAmount, orderNumber) = await CreateOrderAsync(saga, ct);
            saga.MoveToOrderCreated(orderId, totalAmount, orderNumber);

            if (!await _repo.TrySaveChangesAsync(ct))
            {
                _logger.LogWarning("Concurrency conflict saving saga {SagaId} after order creation", saga.Id);
                return false;
            }

            // Step 2: Reserve Inventory
            var (reservationId, reservationExpiresAt) = await ReserveInventoryAsync(saga, ct);
            saga.MoveToReserved(reservationId, reservationExpiresAt);

            if (!await _repo.TrySaveChangesAsync(ct))
            {
                await CompensateOrderAsync(saga, ct);
                return false;
            }

            // Step 3: Create Payment Intent
            var (paymentIntentId, paymentUrl, paymentTimeoutAt) = await CreatePaymentIntentAsync(saga, ct);

            saga.MoveToPaymentPending(paymentUrl, paymentIntentId, paymentTimeoutAt);

            if (!await _repo.TrySaveChangesAsync(ct))
            {
                await CompensateReservationAsync(saga, ct);
                await CompensateOrderAsync(saga, ct);
                return false;
            }

            _logger.LogInformation("Saga {SagaId} confirmed successfully", saga.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error confirming saga {SagaId}", saga.Id);
            saga.StartCompensation(ex.Message);
            await _repo.TrySaveChangesAsync(ct);
            await CompensateAsync(saga, ct);
            return false;
        }
    }

    public async Task<bool> HandlePaymentCompletedAsync(int paymentIntentId, string transactionId, CancellationToken ct)
    {
        var saga = await _repo.FindByPaymentIntentIdAsync(paymentIntentId, ct);
        if (saga == null)
        {
            _logger.LogWarning("Saga not found for payment intent {PaymentIntentId}", paymentIntentId);
            return false;
        }

        if (saga.Status != CheckoutSagaStatus.PaymentPending)
        {
            _logger.LogInformation("Saga {SagaId} already processed payment", saga.Id);
            return true;
        }

        try
        {
            // Confirm inventory reservation
            await ConfirmInventoryReservationAsync(saga, ct);

            // Mark order as paid
            await MarkOrderPaidAsync(saga, transactionId, ct);

            await MarkCheckedOutCartAsync(saga, ct);

            saga.MarkCompleted();

            if (!await _repo.TrySaveChangesAsync(ct))
            {
                _logger.LogWarning("Concurrency conflict completing saga {SagaId}", saga.Id);
                return false;
            }

            _logger.LogInformation("Saga {SagaId} completed successfully", saga.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling payment completion for saga {SagaId}", saga.Id);
            saga.IncrementRetry(ex.Message);
            await _repo.TrySaveChangesAsync(ct);

            if (!saga.CanRetry())
            {
                saga.StartCompensation("max_retries_exceeded");
                await _repo.TrySaveChangesAsync(ct);
                await CompensateAsync(saga, ct);
            }

            return false;
        }
    }

    public async Task<bool> HandlePaymentFailedAsync(int paymentIntentId, string reason, CancellationToken ct)
    {
        var saga = await _repo.FindByPaymentIntentIdAsync(paymentIntentId, ct);
        if (saga == null) return false;

        saga.StartCompensation(reason);
        await _repo.TrySaveChangesAsync(ct);
        await CompensateAsync(saga, ct);

        return true;
    }

    public async Task ProcessExpiredQuotesAsync(CancellationToken ct)
    {
        var expiredSagas = await _repo.ListDueForQuoteExpiryAsync(DateTimeOffset.UtcNow, ct);

        foreach (var saga in expiredSagas)
        {
            saga.MarkExpired("quote_expired");
            await _repo.TrySaveChangesAsync(ct);
            _logger.LogInformation("Saga {SagaId} quote expired", saga.Id);
        }
    }

    public async Task ProcessExpiredReservationsAsync(CancellationToken ct)
    {
        var expiredSagas = await _repo.ListDueForReservationExpiryAsync(DateTimeOffset.UtcNow, ct);

        foreach (var saga in expiredSagas)
        {
            saga.StartCompensation("reservation_expired");
            await _repo.TrySaveChangesAsync(ct);
            await CompensateAsync(saga, ct);
        }
    }

    public async Task ProcessPaymentTimeoutsAsync(CancellationToken ct)
    {
        var timedOutSagas = await _repo.ListDueForPaymentTimeoutAsync(DateTimeOffset.UtcNow, ct);

        foreach (var saga in timedOutSagas)
        {
            saga.StartCompensation("payment_timeout");
            await _repo.TrySaveChangesAsync(ct);
            await CompensateAsync(saga, ct);
        }
    }

    public async Task ProcessPendingCompensationsAsync(CancellationToken ct)
    {
        var pendingSagas = await _repo.ListPendingCompensationAsync(ct);

        foreach (var saga in pendingSagas)
        {
            await CompensateAsync(saga, ct);
        }
    }

    // Private helper methods using gRPC
    private async Task<(int orderId, decimal totalAmount, string orderNumber)> CreateOrderAsync(
        CheckoutSaga saga, CancellationToken ct)
    {
        _logger.LogInformation("Creating order via gRPC for saga {SagaId}", saga.Id);

        var request = new CreateOrderRequest
        {
            QuoteId = saga.QuoteId,
            UserId = saga.UserId,
            CartId = saga.CartId
        };

        var response = await _orderClient.CreateOrder(request);

        if (response == null)
            throw new InvalidOperationException("Failed to create order");

        // Fetch order details to get currency and amount
        var orderDetails = await _orderClient.GetOrder(new GetOrderRequest { OrderId = response.OrderId });

        return (response.OrderId, (decimal)orderDetails.Amount, orderDetails.OrderNumber);
    }

    private async Task<(int reservationId, DateTimeOffset expiresAt)> ReserveInventoryAsync(
        CheckoutSaga saga, CancellationToken ct)
    {
        _logger.LogInformation("Reserving inventory via gRPC for saga {SagaId}", saga.Id);

        // Fetch cart items via gRPC
        var cartResponse = await _cartClient.GetCartByUserIdAsync(saga.UserId);

        if (cartResponse?.Items == null || cartResponse.Items.Count == 0)
        {
            throw new InvalidOperationException("Cart is empty");
        }

        // Map cart items to inventory reservation items
        var reservationItems = cartResponse.Items.Select(item => new InventoryReservationItem
        {
            ProductId = item.ProductId,
            Quantity = item.Quantity
        }).ToList();

        // Reserve inventory via gRPC
        var request = new ReserveInventoryRequest
        {
            OrderId = saga.OrderId!.Value,
            TtlSeconds = 15 * 60 // 15 minutes
        };
        request.Items.AddRange(reservationItems);

        var response = await _inventoryClient.Reserve(request);

        if (!response.Reserved || response.ReservationId == null)
            throw new InvalidOperationException(response.Message ?? "Failed to reserve inventory");

        return (response.ReservationId.Value, DateTimeOffset.UtcNow.AddMinutes(15));
    }

    private async Task<(int intentId, string paymentUrl, DateTimeOffset timeoutAt)> CreatePaymentIntentAsync(
        CheckoutSaga saga, CancellationToken ct)
    {
        _logger.LogInformation("Creating payment intent via gRPC for saga {SagaId}", saga.Id);

        var request = new CreatePaymentRequest
        {
            OrderId = saga.OrderId!.Value,
            OrderNumber = saga.OrderNumber,
            Amount = (double)saga.TotalAmount,
            Currency = saga.Currency,
            Provider = saga.PaymentProvider,
            Method = "",
            ReturnUrl = _configuration["ClientApp"] + "/checkout/success",
            CancelUrl = _configuration["ClientApp"] + "/checkout/cancel",
            UserId = saga.UserId
        };

        // Add metadata
        request.Metadata.Add("sagaId", saga.Id.ToString());
        request.Metadata.Add("quoteId", saga.QuoteId ?? "");

        var response = await _paymentClient.CreatePayment(request);

        if (response?.PaymentId == null)
            throw new InvalidOperationException("Failed to create payment intent");

        return (response.PaymentId.Value, response.PaymentUrl, DateTimeOffset.UtcNow.AddMinutes(15));
    }

    private async Task ConfirmInventoryReservationAsync(CheckoutSaga saga, CancellationToken ct)
    {
        _logger.LogInformation("Confirming inventory reservation via gRPC for saga {SagaId}", saga.Id);

        var request = new ConfirmReservationRequest
        {
            OrderId = saga.OrderId!.Value
        };

        await _inventoryClient.ConfirmReservation(request);
    }

    private async Task MarkOrderPaidAsync(CheckoutSaga saga, string transactionId, CancellationToken ct)
    {
        _logger.LogInformation("Marking order as paid via gRPC for saga {SagaId}", saga.Id);

        var request = new MarkOrderPaidRequest
        {
            OrderId = saga.OrderId!.Value,
            TransactionId = int.Parse(transactionId)
        };

        await _orderClient.MarkPaid(request);
    }

    private async Task MarkCheckedOutCartAsync(CheckoutSaga saga, CancellationToken ct)
    {
        _logger.LogInformation("Marking order as paid via gRPC for saga {SagaId}", saga.Id);

        var request = new MarkCheckedOutRequest
        {
            UserId = saga.UserId,
        };

        await _cartClient.MarkCheckedOut(request);
    }

    // Compensation methods using gRPC
    private async Task CompensateAsync(CheckoutSaga saga, CancellationToken ct)
    {
        _logger.LogInformation("Starting compensation for saga {SagaId}", saga.Id);

        try
        {
            // Compensate in reverse order of creation
            if (saga.PaymentIntentId != null && !saga.PaymentCompensated)
            {
                await CompensatePaymentAsync(saga, ct);
            }

            if (saga.ReservationId != null && !saga.ReservationCompensated)
            {
                await CompensateReservationAsync(saga, ct);
            }

            if (saga.OrderId != null && !saga.OrderCompensated)
            {
                await CompensateOrderAsync(saga, ct);
            }

            saga.CompleteCompensation();
            await _repo.TrySaveChangesAsync(ct);

            _logger.LogInformation("Compensation completed for saga {SagaId}", saga.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during compensation for saga {SagaId}", saga.Id);
            saga.IncrementRetry(ex.Message);
            await _repo.TrySaveChangesAsync(ct);
        }
    }

    private async Task CompensatePaymentAsync(CheckoutSaga saga, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Compensating payment via gRPC for saga {SagaId}", saga.Id);

            var request = new CancelPaymentRequest
            {
                PaymentId = saga.PaymentIntentId!.Value
            };

            await _paymentClient.CancelPayment(request);

            saga.MarkPaymentCompensated();
            await _repo.TrySaveChangesAsync(ct);

            _logger.LogInformation("Payment compensated for saga {SagaId}", saga.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to compensate payment for saga {SagaId}", saga.Id);
            throw;
        }
    }

    private async Task CompensateReservationAsync(CheckoutSaga saga, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Compensating reservation via gRPC for saga {SagaId}", saga.Id);

            var request = new ReleaseReservationRequest
            {
                OrderId = saga.OrderId!.Value
            };

            await _inventoryClient.ReleaseReservation(request);

            saga.MarkReservationCompensated();
            await _repo.TrySaveChangesAsync(ct);

            _logger.LogInformation("Reservation compensated for saga {SagaId}", saga.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to compensate reservation for saga {SagaId}", saga.Id);
            throw;
        }
    }

    private async Task CompensateOrderAsync(CheckoutSaga saga, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Compensating order via gRPC for saga {SagaId}", saga.Id);

            var request = new CancelOrderRequest
            {
                OrderId = saga.OrderId!.Value,
                Reason = saga.LastError ?? "compensation"
            };

            await _orderClient.CancelOrder(request);

            saga.MarkOrderCompensated();
            await _repo.TrySaveChangesAsync(ct);

            _logger.LogInformation("Order compensated for saga {SagaId}", saga.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to compensate order for saga {SagaId}", saga.Id);
            throw;
        }
    }
}