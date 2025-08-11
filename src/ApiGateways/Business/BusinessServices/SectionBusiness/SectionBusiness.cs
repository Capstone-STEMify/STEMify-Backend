using Business.Extensions.Mapping;
using Business.Models.Section;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.SectionGrpcProxy;
using Shared.Protos.Resource;
using SectionResponse = Business.Models.Section.SectionResponse;

namespace Business.BusinessServices.SectionBusiness
{
    public class SectionBusiness : ISectionBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly ISectionServiceProxy _sectionServiceProxy;
        private readonly ILogger<SectionBusiness> _logger;

        public SectionBusiness(
            ICacheRedis cache,
            ISectionServiceProxy sectionServiceProxy,
            ILogger<SectionBusiness> logger
        )
        {
            _cache = cache;
            _sectionServiceProxy = sectionServiceProxy;
            _logger = logger;
        }

        public async Task<SectionResponse> GetSectionByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Section_By_Id}{id}";
            SectionResponse section = null;

            try
            {
                section = await _cache.GetAsync<SectionResponse>(cacheKey);
                if (section != null)
                {
                    _logger.LogInformation("Returned section {SectionId} from cache.", id);
                    return section;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for section {SectionId}.",
                    id
                );
            }
            var sectionGrpcResponse = await _sectionServiceProxy.GetSectionByIdAsync(id);
            section = sectionGrpcResponse.ToSectionResponse();

            if (section == null)
            {
                _logger.LogWarning("Section {SectionId} not found.", id);
                throw new Exception("Section not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, section, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached section {SectionId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache section {SectionId}. Continuing without caching.",
                    id
                );
            }

            return section;
        }

        public async Task<List<SectionResponse>> GetAllSectionsAsync()
        {
            try
            {
                var result = await _sectionServiceProxy.GetAllSectionsAsync();
                _logger.LogInformation(
                    "Fetched {Count} sections from gRPC.",
                    result.Sections.Count
                );

                if (result.Sections.Count == 0)
                {
                    _logger.LogInformation("No sections found.");
                    return new List<SectionResponse>();
                }

                var sections = result.Sections.Select(c => c.ToSectionResponse()).ToList();

                return sections;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllSectionsAsync");
                throw;
            }
        }

        public async Task<SectionResponse> CreateSectionAsync(SectionCreateRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Creating section with Description: {Description}",
                    request.Description
                );
                var sectionCreateRequest = request.ToCreateSectionRequest();

                var result = await _sectionServiceProxy.CreateSectionAsync(sectionCreateRequest);
                _logger.LogInformation("Created section {SectionId}.", result.Id);

                var response = result.ToSectionResponse();

                // Cleared cache for course, lesson
                var cacheKey = $"{CacheKeys.Key_Lesson_By_Id}{request.LessonId}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for lesson {LessonId}.", request.LessonId);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateSectionAsync");
                throw;
            }
        }

        public async Task<SectionResponse> UpdateSectionAsync(int id, SectionUpdateRequest request)
        {
            var sectionUpdateRequest = request.ToUpdateSectionRequest();
            sectionUpdateRequest.Id = id;

            var updatedSection = await _sectionServiceProxy.UpdateSectionAsync(
                sectionUpdateRequest
            );
            _logger.LogInformation("Updated section {SectionId} via gRPC.", updatedSection.Id);

            var response = updatedSection.ToSectionResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Section_By_Id}{updatedSection.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for section {SectionId}.", updatedSection.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for section {SectionId}.",
                    updatedSection.Id
                );
            }

            return response;
        }

        public async Task DeleteSectionAsync(int id)
        {
            await _sectionServiceProxy.DeleteSectionAsync(id);
            _logger.LogInformation("Deleted section {SectionId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Section_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for section {SectionId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for section {SectionId}.", id);
            }
        }

        public async Task<PageList<SectionResponse>> GetPagedSectionListAsync(SectionParams request)
        {
            try
            {
                var pagedRequest = request.ToGetSectionsRequest();
                var result = await _sectionServiceProxy.GetPagedSectionList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged section list with {Count} sections.",
                    result.TotalCount
                );

                return result.ToPagedSectionResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedSectionList");
                throw;
            }
        }

        public async Task UpdateSectionsOrderAsync(int lessonId, IReadOnlyList<int> orderedSectionIds)
        {
            var sectionsOrderUpdateRequest = new UpdateSectionsOrderRequest
            {
                LessonId = lessonId,
                OrderedSectionIds = { orderedSectionIds }
            };

            await _sectionServiceProxy.UpdateSectionsOrderAsync(
                sectionsOrderUpdateRequest
            );
            try
            {
                var cacheKey = $"{CacheKeys.Key_Lesson_By_Id}{lessonId}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for lesson {LessonId}.", lessonId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for lesson {LessonId}.", lessonId);
            }
            _logger.LogInformation("Updated sections order of lesson with ID {id} via gRPC.", lessonId);
        }
    }
}
