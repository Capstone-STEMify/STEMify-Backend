using Business.Models.User;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.UserBusiness
{
    public interface IUserBusiness
    {
        Task<UserResponse> GetUserByIdAsync(string userId);
        Task<UserCreateResponse> CreateUserAsync(UserCreateRequest request);
        Task<UserUpdateResponse> UpdateUserAsync(string id, UserUpdateRequest request);
        Task<UserDeleteResponse> DeleteUserAsync(string id);
        Task<PageList<UserResponse>> GetPagedUserListAsync(UserParams request);
    }
}
