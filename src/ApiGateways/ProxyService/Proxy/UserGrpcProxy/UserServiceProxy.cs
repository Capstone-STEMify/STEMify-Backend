using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;
using Shared.Protos.User;

namespace ProxyService.Proxy.UserGrpcProxy
{
    public class UserServiceProxy : BaseProxy, IUserServiceProxy
    {
        private readonly GrpcUser.GrpcUserClient _userClient;
        private readonly ILogger<UserServiceProxy> _logger;

        public UserServiceProxy(
            GrpcUser.GrpcUserClient userClient,
            ILogger<UserServiceProxy> logger
        )
            : base(typeof(UserServiceProxy))
        {
            _userClient = userClient ?? throw new ArgumentNullException(nameof(userClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<GrpcUserResponse> GetUserByIdAsync(string userId)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to GetUserAsync - UserId: {UserId}",
                    userId
                );

                var request = new GetUserRequest { Id = userId };
                var response = await _userClient.GetUserByIdAsync(request);

                _logger.LogInformation(
                    "✅ GetUserAsync completed successfully - UserId: {UserId}",
                    userId
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC GetUserAsync failed - UserId: {UserId}, Status: {StatusCode}, Detail: {Detail}",
                    userId,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in GetUserAsync - UserId: {UserId}",
                    userId
                );
                throw;
            }
        }

        public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to CreateUserAsync - Title: {Title}",
                    request.Email
                );

                var response = await _userClient.CreateUserAsync(request);

                _logger.LogInformation(
                    "✅ CreateUserAsync completed successfully - UserId: {UserId}",
                    response.UserId
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC CreateUserAsync failed - Email: {Email}, Status: {StatusCode}, Detail: {Detail}",
                    request.Email,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in CreateUserAsync - Email: {Email}",
                    request.Email
                );
                throw;
            }
        }

        public async Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to UpdateUserAsync - UserId: {UserId}",
                    request.Id
                );

                var response = await _userClient.UpdateUserAsync(request);

                _logger.LogInformation(
                    "✅ UpdateUserAsync completed successfully - UserId: {UserId}",
                    request.Id
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC UpdateUserAsync failed - UserId: {UserId}, Status: {StatusCode}, Detail: {Detail}",
                    request.Id,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in UpdateUserAsync - UserId: {UserId}",
                    request.Id
                );
                throw;
            }
        }

        public async Task<DeleteUserResponse> DeleteUserAsync(string userId)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to DeleteUserAsync - UserId: {UserId}",
                    userId
                );

                var request = new DeleteUserRequest { Id = userId };
                return await _userClient.DeleteUserAsync(request);

                _logger.LogInformation(
                    "✅ DeleteUserAsync completed successfully - UserId: {UserId}",
                    userId
                );
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC DeleteUserAsync failed - UserId: {UserId}, Status: {StatusCode}, Detail: {Detail}",
                    userId,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in DeleteUserAsync - UserId: {UserId}",
                    userId
                );
                throw;
            }
        }

        public async Task<PagedUserList> GetPagedUserList(QueryUsersRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to QueryUsersAsync - PageNumber: {PageNumber}, PageSize: {PageSize}",
                    request.PageNumber,
                    request.PageSize
                );

                // 🔧 Validate request parameters to prevent serialization issues
                ValidateQueryUsersRequest(request);

                _logger.LogInformation(
                    "📡 gRPC Request Details - Protocol: HTTP/2, ContentType: application/grpc"
                );

                var response = await _userClient.QueryUsersAsync(request);

                _logger.LogInformation(
                    "✅ gRPC call completed successfully - TotalCount: {TotalCount}, Items: {ItemCount}",
                    response.TotalCount,
                    response.Users.Count
                );

                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC call failed for QueryUsersAsync - PageNumber: {PageNumber}, Status: {StatusCode}, Detail: {Detail}",
                    request.PageNumber,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );

                // 🔧 Enhanced error handling for specific gRPC status codes
                switch (ex.Status.StatusCode)
                {
                    case StatusCode.Unavailable:
                        _logger.LogError(
                            "🔧 Service unavailable - Resource service may be down or unreachable"
                        );
                        throw new InvalidOperationException(
                            "Resource service is currently unavailable. Please try again later.",
                            ex
                        );

                    case StatusCode.DeadlineExceeded:
                        _logger.LogError(
                            "🔧 Request timeout - The operation took too long to complete"
                        );
                        throw new TimeoutException("The request timed out. Please try again.", ex);

                    case StatusCode.Internal:
                        _logger.LogError(
                            "🔧 Internal server error - Resource service encountered an error"
                        );
                        throw new InvalidOperationException(
                            "An internal error occurred in the Resource service.",
                            ex
                        );

                    case StatusCode.InvalidArgument:
                        _logger.LogError("🔧 Invalid argument - Request parameters are invalid");
                        throw new ArgumentException("Invalid request parameters.", ex);

                    default:
                        _logger.LogError(
                            "🔧 Unknown gRPC error - Status: {StatusCode}",
                            ex.Status.StatusCode
                        );
                        throw new InvalidOperationException(
                            $"gRPC call failed with status: {ex.Status.StatusCode}",
                            ex
                        );
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ HTTP request failed for QueryUsersAsync - Network or connection issue"
                );
                throw new InvalidOperationException(
                    "Network connection failed. Please check your connection and try again.",
                    ex
                );
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Request timeout for QueryUsersAsync - Operation was cancelled"
                );
                throw new TimeoutException("The request was cancelled due to timeout.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error for QueryUsersAsync - PageNumber: {PageNumber}",
                    request.PageNumber
                );
                throw;
            }
        }

        private void ValidateQueryUsersRequest(QueryUsersRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(
                    nameof(request),
                    "QueryUsersRequest cannot be null"
                );

            // Validate required fields
            if (request.PageNumber < 1)
            {
                _logger.LogWarning(
                    "⚠️ Invalid PageNumber: {PageNumber}, setting to 1",
                    request.PageNumber
                );
                request.PageNumber = 1;
            }

            if (request.PageSize < 1 || request.PageSize > 100)
            {
                _logger.LogWarning(
                    "⚠️ Invalid PageSize: {PageSize}, setting to 10",
                    request.PageSize
                );
                request.PageSize = 10;
            }
        }
    }
}
