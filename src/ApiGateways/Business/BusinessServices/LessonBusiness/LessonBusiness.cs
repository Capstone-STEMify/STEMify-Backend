using Business.Extensions.Mapping;
using Business.Models.Lesson;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.LessonGrpcProxy;
using Shared.Protos.Resource;
using LessonResponse = Business.Models.Lesson.LessonResponse;

namespace Business.BusinessServices.LessonBusiness
{
    public class LessonBusiness : ILessonBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly ILessonServiceProxy _lessonServiceProxy;
        private readonly ILogger<LessonBusiness> _logger;

        public LessonBusiness(
            ICacheRedis cache,
            ILessonServiceProxy lessonServiceProxy,
            ILogger<LessonBusiness> logger
        )
        {
            _cache = cache;
            _lessonServiceProxy = lessonServiceProxy;
            _logger = logger;
        }

        public async Task<LessonResponse> GetLessonByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Lesson_By_Id}{id}";
            LessonResponse lesson = null;

            try
            {
                lesson = await _cache.GetAsync<LessonResponse>(cacheKey);
                if (lesson != null)
                {
                    _logger.LogInformation("Returned lesson {LessonId} from cache.", id);
                    return lesson;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for lesson {LessonId}.",
                    id
                );
            }
            var lessonGrpcResponse = await _lessonServiceProxy.GetLessonByIdAsync(id);
            lesson = lessonGrpcResponse.ToLessonResponse();

            if (lesson == null)
            {
                _logger.LogWarning("Lesson {LessonId} not found.", id);
                throw new Exception("Lesson not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, lesson, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached lesson {LessonId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache lesson {LessonId}. Continuing without caching.",
                    id
                );
            }

            return lesson;
        }

        public async Task<List<LessonResponse>> GetAllLessonsAsync()
        {
            try
            {
                var result = await _lessonServiceProxy.GetAllLessonsAsync();
                _logger.LogInformation("Fetched {Count} lessons from gRPC.", result.Lessons.Count);

                if (result.Lessons.Count == 0)
                {
                    _logger.LogInformation("No lessons found.");
                    return new List<LessonResponse>();
                }

                var lessons = result.Lessons.Select(c => c.ToLessonResponse()).ToList();

                return lessons;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllLessonsAsync");
                throw;
            }
        }

        public async Task<LessonResponse> CreateLessonAsync(LessonCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Creating lesson with title: {Title}", request.Title);
                var lessonCreateRequest = await request.ToCreateLessonRequest();

                var result = await _lessonServiceProxy.CreateLessonAsync(lessonCreateRequest);
                _logger.LogInformation("Created lesson {LessonId}.", result.Id);

                var response = result.ToLessonResponse();

                // Cleared cache for course
                var cacheKey = $"{CacheKeys.Key_Course_By_Id}{request.CourseId}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for course {CourseId}.", request.CourseId);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateLessonAsync");
                throw;
            }
        }

        public async Task<LessonResponse> UpdateLessonAsync(int id, LessonUpdateRequest request)
        {
            var lessonUpdateRequest = await request.ToUpdateLessonRequest();
            lessonUpdateRequest.Id = id;

            var updatedLesson = await _lessonServiceProxy.UpdateLessonAsync(lessonUpdateRequest);
            _logger.LogInformation("Updated lesson {LessonId} via gRPC.", updatedLesson.Id);

            var response = updatedLesson.ToLessonResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Lesson_By_Id}{updatedLesson.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for lesson {LessonId}.", updatedLesson.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for lesson {LessonId}.",
                    updatedLesson.Id
                );
            }

            return response;
        }

        public async Task DeleteLessonAsync(int id)
        {
            await _lessonServiceProxy.DeleteLessonAsync(id);
            _logger.LogInformation("Deleted lesson {LessonId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Lesson_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for lesson {LessonId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for lesson {LessonId}.", id);
            }
        }

        public async Task<PageList<LessonResponse>> GetPagedLessonListAsync(LessonParams request)
        {
            try
            {
                var pagedRequest = request.ToGetLessonsRequest();
                var result = await _lessonServiceProxy.GetPagedLessonList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged lesson list with {Count} lessons.",
                    result.TotalCount
                );

                return result.ToPagedLessonResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedLessonList");
                throw;
            }
        }

        public async Task UpdateLessonsOrderAsync(int courseId, IReadOnlyList<int> orderedLessonIds)
        {
            var lessonsOrderUpdateRequest = new UpdateLessonsOrderRequest
            {
                CourseId = courseId,
                OrderedLessonIds = { orderedLessonIds },
            };

            await _lessonServiceProxy.UpdateLessonsOrderAsync(lessonsOrderUpdateRequest);
            _logger.LogInformation(
                "Updated lessons order of course with ID {id} via gRPC.",
                courseId
            );
        }
    }
}
