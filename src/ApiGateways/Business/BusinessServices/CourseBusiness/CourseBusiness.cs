using CacheRedis.Cache;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.CourseGrpcProxy;
using Shared.Protos.Resource;

namespace Business.BusinessServices.CourseBusiness
{
    public class CourseBusiness : ICourseBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly ICourseServiceProxy _courseServiceProxy;
        private readonly ILogger<CourseBusiness> _logger;

        public CourseBusiness(
            ICacheRedis cache,
            ICourseServiceProxy courseServiceProxy,
            ILogger<CourseBusiness> logger)
        {
            _cache = cache;
            _courseServiceProxy = courseServiceProxy;
            _logger = logger;
        }

        public async Task<CourseResponse> GetCourseByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Course_By_Id}{id}";
            CourseResponse course = null;

            try
            {
                course = await _cache.GetAsync<CourseResponse>(cacheKey);
                if (course != null)
                {
                    _logger.LogInformation("Returned course {CourseId} from cache.", id);
                    return course;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis unavailable or failed on GetAsync for course {CourseId}.", id);
            }

            course = await _courseServiceProxy.GetCourseByIdAsync(id);
            if (course == null)
            {
                _logger.LogWarning("Course {CourseId} not found.", id);
                throw new Exception("Course not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, course, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached course {CourseId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to cache course {CourseId}. Continuing without caching.", id);
            }

            return course;
        }

        public async Task<CourseList> GetAllCoursesAsync()
        {
            try
            {
                var result = await _courseServiceProxy.GetAllCoursesAsync();
                _logger.LogInformation("Fetched {Count} courses from gRPC.", result.Courses.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllCoursesAsync");
                throw;
            }
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            try
            {
                var result = await _courseServiceProxy.CreateCourseAsync(request);
                _logger.LogInformation("Created course {CourseId}.", result.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateCourseAsync");
                throw;
            }
        }

        public async Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request)
        {
            var updatedCourse = await _courseServiceProxy.UpdateCourseAsync(request);
            _logger.LogInformation("Updated course {CourseId} via gRPC.", updatedCourse.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Course_By_Id}{updatedCourse.Id}";
                await _cache.SetAsync(cacheKey, updatedCourse, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for course {CourseId}.", updatedCourse.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update cache for course {CourseId}.", updatedCourse.Id);
            }

            return updatedCourse;
        }


        public async Task DeleteCourseAsync(int id)
        {
            await _courseServiceProxy.DeleteCourseAsync(id);
            _logger.LogInformation("Deleted course {CourseId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Course_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for course {CourseId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for course {CourseId}.", id);
            }
        }

        public async Task<PagedCourseList> GetPagedCourseList(QueryCoursesRequest request)
        {
            try
            {
                var result = await _courseServiceProxy.GetPagedCourseList(request);
                _logger.LogInformation("Fetched paged course list with {Count} courses.", result.TotalCount);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedCourseList");
                throw;
            }
        }
    }
}