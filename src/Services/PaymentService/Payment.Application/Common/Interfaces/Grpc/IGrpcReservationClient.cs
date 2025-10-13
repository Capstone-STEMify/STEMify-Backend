using Shared.Protos.Product;

namespace Payment.Application.Common.Interfaces.Grpc
{
    public interface IGrpcReservationClient
    {
        Task<ReserveInventoryDetail> GetReservation(GetReservationRequest request);
    }
}
