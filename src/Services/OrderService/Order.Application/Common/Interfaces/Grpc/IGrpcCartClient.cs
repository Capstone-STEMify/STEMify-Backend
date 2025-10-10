using Shared.Protos.Cart;

namespace Order.Application.Common.Interfaces.Grpc
{
    public interface IGrpcCartClient
    {
        Task<CartResponse> GetCartByUserIdAsync(string id);
    }
}
