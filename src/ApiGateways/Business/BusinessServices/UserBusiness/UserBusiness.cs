using Business.Extensions.Mapping;
using Business.Models.User;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.UserGrpcProxy;

namespace Business.BusinessServices.UserBusiness
{
    public class UserBusiness : IUserBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IUserServiceProxy _userServiceProxy;
        private readonly ILogger<UserBusiness> _logger;

        public UserBusiness(
            ICacheRedis cache,
            IUserServiceProxy userServiceProxy,
            ILogger<UserBusiness> logger
        )
        {
            _cache = cache;
            _userServiceProxy = userServiceProxy;
            _logger = logger;
        }

        public async Task<UserResponse> GetUserByIdAsync(string id)
        {
            var cacheKey = $"{CacheKeys.Key_User_By_Id}{id}";
            UserResponse user = null;

            try
            {
                user = await _cache.GetAsync<UserResponse>(cacheKey);
                if (user != null)
                {
                    _logger.LogInformation("Returned user {UserId} from cache.", id);
                    return user;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for user {UserId}.",
                    id
                );
            }
            var userGrpcResponse = await _userServiceProxy.GetUserByIdAsync(id);
            user = userGrpcResponse.ToUserResponse();

            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found.", id);
                throw new Exception("User not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, user, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached user {UserId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache user {UserId}. Continuing without caching.",
                    id
                );
            }

            return user;
        }

        public async Task<UserCreateResponse> CreateUserAsync(UserCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Creating user with email: {Email}", request.Email);
                var userCreateRequest = await request.ToCreateUserRequest();

                var result = await _userServiceProxy.CreateUserAsync(userCreateRequest);
                _logger.LogInformation("Created user {UserId}.", result.UserId);

                var response = new UserCreateResponse
                {
                    UserId = Guid.Parse(result.UserId),
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateUserAsync");
                throw;
            }
        }

        public async Task<UserUpdateResponse> UpdateUserAsync(string id, UserUpdateRequest request)
        {
            var userUpdateRequest = await request.ToUpdateUserRequest();
            userUpdateRequest.Id = id;

            var updatedUser = await _userServiceProxy.UpdateUserAsync(userUpdateRequest);
            _logger.LogInformation("Updated user {UserId} via gRPC.", id);

            var response = new UserUpdateResponse()
            {
                IsSuccess = updatedUser.IsSuccess,
            };

            try
            {
                var cacheKey = $"{CacheKeys.Key_User_By_Id}{id}";
                //await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Updated cache for user {UserId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for user {UserId}.",
                    id
                );
            }

            return response;
        }

        public async Task<UserDeleteResponse> DeleteUserAsync(string id)
        {
            var result = await _userServiceProxy.DeleteUserAsync(id);
            _logger.LogInformation("Deleted user {UserId} via gRPC.", id);
            var response = new UserDeleteResponse
            {
                IsSuccess = result.IsSuccess,
            };
            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to delete user {UserId}.", id);
                return response;
            }

            _logger.LogInformation("User {UserId} deleted successfully.", id);
            try
            {
                var cacheKey = $"{CacheKeys.Key_User_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for user {UserId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for user {UserId}.", id);
            }
            return response;
        }

        public async Task<PageList<UserResponse>> GetPagedUserListAsync(UserParams request)
        {
            try
            {
                var pagedRequest = request.ToGetUsersRequest();
                var result = await _userServiceProxy.GetPagedUserList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged user list with {Count} users.",
                    result.TotalCount
                );

                return result.ToPagedUserResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedUserList");
                throw;
            }
        }
    }
}
