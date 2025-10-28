using Shared.Protos.User;

namespace Order.Application.Common.Interfaces.Grpc
{
    public interface IGrpcUserClient
    {
        Task<GrpcUserResponse> GetUserByIdAsync(Guid id);
        Task<CheckUserExistsResponse> CheckUserExists(List<string> email);
    }
}
