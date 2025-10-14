using Grpc.Core;
using Shared.Protos.Payment;

namespace Saga.Orchestrator.Services
{
    public interface IGrpcPaymentClient
    {
        Task<Shared.Protos.Payment.CreatePaymentResponse> CreatePayment(CreatePaymentRequest request);
        Task CancelPayment(CancelPaymentRequest request);
    }

    public class GrpcPaymentClient : IGrpcPaymentClient
    {
        private readonly ILogger<GrpcPaymentClient> _logger;
        private readonly PaymentService.PaymentServiceClient _client;

        public GrpcPaymentClient(ILogger<GrpcPaymentClient> logger, PaymentService.PaymentServiceClient client)
        {
            _logger = logger;
            _client = client;
        }

        public async Task<Shared.Protos.Payment.CreatePaymentResponse> CreatePayment(CreatePaymentRequest request)
        {
            try
            {
                return await _client.CreatePaymentAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when creating payment for order {OrderId}", request.OrderId);
                throw new Exception($"Failed to create payment: {ex.Status.Detail}", ex);
            }
        }

        public async Task CancelPayment(CancelPaymentRequest request)
        {
            try
            {
                await _client.CancelPaymentAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when cancelling payment {PaymentId}", request.PaymentId);
                throw new Exception($"Failed to cancel payment: {ex.Status.Detail}", ex);
            }
        }
    }
}