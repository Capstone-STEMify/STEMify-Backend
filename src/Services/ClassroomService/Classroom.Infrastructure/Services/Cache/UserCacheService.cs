using Caching.Cache;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Classroom.Infrastructure.Services.Cache
{
    public class UserCacheService : IUserCacheService
    {
        private readonly ICacheRedis _cache;
        private readonly IGrpcUserClient _grpcUserClient;
        private readonly ILogger<CourseCacheService> _logger;
        private readonly TimeSpan _defaultTtl = TimeSpan.FromDays(1);

        public UserCacheService(
            ICacheRedis cache,
            IGrpcUserClient grpcUserClient,
            ILogger<CourseCacheService> logger
        )
        {
            _grpcUserClient = grpcUserClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<UserModel> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var key = $"{CacheKeys.Key_User_By_Id}{id}";
            _logger.LogInformation("Retrieving user with id {id} from cache", id);

            // Check cache
            var cached = await _cache.GetAsync<UserModel>(key);
            if (cached != null)
            {
                _logger.LogInformation("User {id} found in cache", id);
                return cached;
            }

            _logger.LogInformation("user {id} not found in cache ==> calling gRPC", id);

            // Call gRPC
            var user = await _grpcUserClient.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User {id} not found via gRPC", id);
                throw new InvalidOperationException($"User {id} not found from gRPC");
            }

            // Fake user data (instead of calling gRPC)
            //var user = new UserModel
            //{
            //    UserId = id.ToString(),
            //    Name = "User Test",
            //    Email = "userTest@example.com",
            //    ImageUrl = "https://firebasestorage.googleapis.com/v0/b/gemify-d7e93.appspot.com/o/attendance_photos%2Fboy1.png?alt=media&token=3a72d1ae-f92e-4420-be0d-5525f884197f",
            //};

            // Cache result
            await _cache.SetAsync(key, user, _defaultTtl);
            _logger.LogInformation("User {id} cached successfully", id);

            return user;
        }
    }
}
