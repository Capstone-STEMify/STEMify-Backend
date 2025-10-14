using Grpc.Core;
using Shared.Protos.Order;

namespace Saga.Orchestrator.Services
{
    public interface IGrpcOrderClient
    {
        Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request);
        Task MarkPaid(MarkOrderPaidRequest request);
        Task MarkPaymentFailed(MarkOrderPaymentFailedRequest request);
        Task CancelOrder(CancelOrderRequest request);
        Task<OrderResponse> GetOrder(GetOrderRequest request);
    }

    public class GrpcOrderClient : IGrpcOrderClient
    {
        private readonly ILogger<GrpcOrderClient> _logger;
        private readonly OrderService.OrderServiceClient _client;

        public GrpcOrderClient(ILogger<GrpcOrderClient> logger, OrderService.OrderServiceClient client)
        {
            _logger = logger;
            _client = client;
        }

        public async Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request)
        {
            try
            {
                var response = await _client.CreateOrderAsync(request);

                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when creating order for quote {QuoteId}", request.QuoteId);
                throw new Exception($"Failed to create order: {ex.Status.Detail}", ex);
            }
        }

        public async Task MarkPaid(MarkOrderPaidRequest request)
        {
            try
            {
                await _client.MarkPaidAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when marking order {OrderId} as paid", request.OrderId);
                throw new Exception($"Failed to mark order as paid: {ex.Status.Detail}", ex);
            }
        }

        public async Task MarkPaymentFailed(MarkOrderPaymentFailedRequest request)
        {
            try
            {
                await _client.MarkPaymentFailedAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when marking payment failed for order {OrderId}", request.OrderId);
                throw new Exception($"Failed to mark payment as failed: {ex.Status.Detail}", ex);
            }
        }

        public async Task CancelOrder(CancelOrderRequest request)
        {
            try
            {
                await _client.CancelOrderAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when cancelling order {OrderId}", request.OrderId);
                throw new Exception($"Failed to cancel order: {ex.Status.Detail}", ex);
            }
        }

        public async Task<OrderResponse> GetOrder(GetOrderRequest request)
        {
            try
            {
                var response = await _client.GetOrderAsync(request);
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when retrieving order {OrderId}", request.OrderId);
                throw new Exception($"Failed to retrieve order: {ex.Status.Detail}", ex);
            }
        }
    }
}