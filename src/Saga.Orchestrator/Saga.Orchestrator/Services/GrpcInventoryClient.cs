using Grpc.Core;
using Shared.Protos.Product;

namespace Saga.Orchestrator.Services
{
    public interface IGrpcInventoryClient
    {
        Task<Shared.Protos.Product.ReserveInventoryResponse> Reserve(ReserveInventoryRequest request);
        Task ConfirmReservation(ConfirmReservationRequest request);
        Task ReleaseReservation(ReleaseReservationRequest request);
        Task<ReserveInventoryDetail> GetReservation(GetReservationRequest request);
    }

    public class GrpcInventoryClient : IGrpcInventoryClient
    {
        private readonly ILogger<GrpcInventoryClient> _logger;
        private readonly InventoryService.InventoryServiceClient _client;

        public GrpcInventoryClient(ILogger<GrpcInventoryClient> logger, InventoryService.InventoryServiceClient client)
        {
            _logger = logger;
            _client = client;
        }

        public async Task<Shared.Protos.Product.ReserveInventoryResponse> Reserve(ReserveInventoryRequest request)
        {
            try
            {
                return await _client.ReserveAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when reserving inventory for order {OrderId}", request.OrderId);
                throw new Exception($"Failed to reserve inventory: {ex.Status.Detail}", ex);
            }
        }

        public async Task ConfirmReservation(ConfirmReservationRequest request)
        {
            try
            {
                await _client.ConfirmReservationAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when confirming reservation for order {OrderId}", request.OrderId);
                throw new Exception($"Failed to confirm reservation: {ex.Status.Detail}", ex);
            }
        }

        public async Task ReleaseReservation(ReleaseReservationRequest request)
        {
            try
            {
                await _client.ReleaseReservationAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when releasing reservation for order {OrderId}", request.OrderId);
                throw new Exception($"Failed to release reservation: {ex.Status.Detail}", ex);
            }
        }

        public async Task<ReserveInventoryDetail> GetReservation(GetReservationRequest request)
        {
            try
            {
                return await _client.GetReservationAsync(request);
            }
            catch (RpcException ex)
            {
                _logger.LogError(ex, "gRPC error when getting reservation for order {OrderId}", request.OrderId);
                throw new Exception($"Failed to get reservation: {ex.Status.Detail}", ex);
            }
        }
    }
}