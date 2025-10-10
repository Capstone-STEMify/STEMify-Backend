using Shared.Protos.Product;

namespace Order.Application.Common.Interfaces.Grpc
{
    public interface IGrpcProductClient
    {
        Task<ProductResponse> GetProductByIdAsync(int productId);
    }
}
