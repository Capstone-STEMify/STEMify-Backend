using Business.Extensions.Mapping;
using Business.Models.Course;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.CourseGrpcProxy;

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
            ILogger<CourseBusiness> logger
        )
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
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for course {CourseId}.",
                    id
                );
            }
            var courseGrpcResponse = await _courseServiceProxy.GetCourseByIdAsync(id);
            course = courseGrpcResponse.ToCourseResponse();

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
                _logger.LogWarning(
                    ex,
                    "Failed to cache course {CourseId}. Continuing without caching.",
                    id
                );
            }

            return course;
        }

        public async Task<List<CourseResponse>> GetAllCoursesAsync()
        {
            try
            {
                var result = await _courseServiceProxy.GetAllCoursesAsync();
                _logger.LogInformation("Fetched {Count} courses from gRPC.", result.Courses.Count);

                if (result.Courses.Count == 0)
                {
                    _logger.LogInformation("No courses found.");
                    return new List<CourseResponse>();
                }

                var courses = result.Courses.Select(c => c.ToCourseResponse()).ToList();

                return courses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllCoursesAsync");
                throw;
            }
        }

        public async Task<CourseResponse> CreateCourseAsync(CourseCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Creating course with title: {Title}", request.Title);
                var courseCreateRequest = await request.ToCreateCourseRequest();

                var result = await _courseServiceProxy.CreateCourseAsync(courseCreateRequest);
                _logger.LogInformation("Created course {CourseId}.", result.Id);

                var response = result.ToCourseResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateCourseAsync");
                throw;
            }
        }

        public async Task<CourseResponse> UpdateCourseAsync(int id, CourseUpdateRequest request)
        {
            var courseUpdateRequest = await request.ToUpdateCourseRequest();
            courseUpdateRequest.Id = id;

            var updatedCourse = await _courseServiceProxy.UpdateCourseAsync(courseUpdateRequest);
            _logger.LogInformation("Updated course {CourseId} via gRPC.", updatedCourse.Id);

            var response = updatedCourse.ToCourseResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Course_By_Id}{updatedCourse.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for course {CourseId}.", updatedCourse.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for course {CourseId}.",
                    updatedCourse.Id
                );
            }

            return response;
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

        public async Task<PageList<CourseResponse>> GetPagedCourseListAsync(CourseParams request)
        {
            try
            {
                var pagedRequest = request.ToGetCoursesRequest();
                var result = await _courseServiceProxy.GetPagedCourseList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged course list with {Count} courses.",
                    result.TotalCount
                );

                return result.ToPagedCourseResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedCourseList");
                throw;
            }
        }
    }
}
