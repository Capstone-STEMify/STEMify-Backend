using Shared.Protos.Order;

namespace Payment.Application.Common.Interfaces.Grpc
{
    public interface IGrpcOrderClient
    {
        Task<OrderResponse> GetOrder(GetOrderRequest request);
    }
}
