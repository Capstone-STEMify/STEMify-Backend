using Caching.Cache;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Models.ClassroomModels;

namespace Classroom.Infrastructure.Services.Cache
{
    public class CourseCacheService : ICourseCacheService
    {
        private readonly ICacheRedis _cache;
        private readonly IGrpcCourseClient _grpcCourseClient;
        private readonly TimeSpan _defaultTtl = TimeSpan.FromDays(1);
        public CourseCacheService(ICacheRedis cache, IGrpcCourseClient grpcCourseClient)
        {
            _grpcCourseClient = grpcCourseClient;
            _cache = cache;
        }
        public async Task<CourseModel> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var key = $"{CacheKeys.Key_Course_By_Id}{id}";

            // Check cache
            var cached = await _cache.GetAsync<CourseModel>(key);
            if (cached != null)
                return cached;

            // Call gRPC
            var course = await _grpcCourseClient.GetCourseByIdAsync(id);
            if (course == null)
                throw new InvalidOperationException($"Course {id} not found from gRPC");

            // Cache result
            await _cache.SetAsync(key, course, _defaultTtl);

            return course;
        }
    }
}
