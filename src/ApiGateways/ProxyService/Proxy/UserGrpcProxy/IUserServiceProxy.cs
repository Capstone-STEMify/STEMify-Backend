using Shared.Protos.User;

namespace ProxyService.Proxy.UserGrpcProxy
{
    public interface IUserServiceProxy
    {
        Task<GrpcUserResponse> GetUserByIdAsync(string userId);
        Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request);
        Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request);
        Task<DeleteUserResponse> DeleteUserAsync(string userId);
        Task<PagedUserList> GetPagedUserList(QueryUsersRequest request);
    }
}
