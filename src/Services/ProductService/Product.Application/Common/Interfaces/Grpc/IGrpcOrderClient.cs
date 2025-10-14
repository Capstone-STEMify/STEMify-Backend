using Shared.Protos.Order;

namespace Product.Application.Common.Interfaces.Grpc
{
    public interface IGrpcOrderClient
    {
        Task<OrderResponse> GetOrder(GetOrderRequest request);
    }
}
