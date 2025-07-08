using Business.Extensions.Mapping;
using Business.Models.Content;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.ContentGrpcProxy;

namespace Business.BusinessServices.ContentBusiness
{
    public class ContentBusiness : IContentBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IContentServiceProxy _contentServiceProxy;
        private readonly ILogger<ContentBusiness> _logger;

        public ContentBusiness(
            ICacheRedis cache,
            IContentServiceProxy contentServiceProxy,
            ILogger<ContentBusiness> logger
        )
        {
            _cache = cache;
            _contentServiceProxy = contentServiceProxy;
            _logger = logger;
        }

        public async Task<ContentResponse> GetContentByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Content_By_Id}{id}";
            ContentResponse content = null;

            try
            {
                content = await _cache.GetAsync<ContentResponse>(cacheKey);
                if (content != null)
                {
                    _logger.LogInformation("Returned content {ContentId} from cache.", id);
                    return content;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for content {ContentId}.",
                    id
                );
            }
            var contentGrpcResponse = await _contentServiceProxy.GetContentByIdAsync(id);
            content = contentGrpcResponse.ToContentResponse();

            if (content == null)
            {
                _logger.LogWarning("Content {ContentId} not found.", id);
                throw new Exception("Content not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, content, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached content {ContentId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache content {ContentId}. Continuing without caching.",
                    id
                );
            }

            return content;
        }

        public async Task<List<ContentResponse>> GetAllContentsAsync()
        {
            try
            {
                var result = await _contentServiceProxy.GetAllContentsAsync();
                _logger.LogInformation(
                    "Fetched {Count} contents from gRPC.",
                    result.Contents.Count
                );

                if (result.Contents.Count == 0)
                {
                    _logger.LogInformation("No contents found.");
                    return new List<ContentResponse>();
                }

                var contents = result.Contents.Select(c => c.ToContentResponse()).ToList();

                return contents;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllContentsAsync");
                throw;
            }
        }

        public async Task<ContentResponse> CreateContentAsync(ContentCreateRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Creating content with ContentName: {ContentName}",
                    request.ContentName
                );
                var contentCreateRequest = await request.ToCreateContentRequest();

                var result = await _contentServiceProxy.CreateContentAsync(contentCreateRequest);
                _logger.LogInformation("Created content {ContentId}.", result.Id);

                var response = result.ToContentResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateContentAsync");
                throw;
            }
        }

        public async Task<ContentResponse> UpdateContentAsync(int id, ContentUpdateRequest request)
        {
            var contentUpdateRequest = await request.ToUpdateContentRequest();
            contentUpdateRequest.Id = id;

            var updatedContent = await _contentServiceProxy.UpdateContentAsync(
                contentUpdateRequest
            );
            _logger.LogInformation("Updated content {ContentId} via gRPC.", updatedContent.Id);

            var response = updatedContent.ToContentResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Content_By_Id}{updatedContent.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for content {ContentId}.", updatedContent.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for content {ContentId}.",
                    updatedContent.Id
                );
            }

            return response;
        }

        public async Task DeleteContentAsync(int id)
        {
            await _contentServiceProxy.DeleteContentAsync(id);
            _logger.LogInformation("Deleted content {ContentId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Content_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for content {ContentId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for content {ContentId}.", id);
            }
        }

        public async Task<PageList<ContentResponse>> GetPagedContentListAsync(ContentParams request)
        {
            try
            {
                var pagedRequest = request.ToGetContentsRequest();
                var result = await _contentServiceProxy.GetPagedContentList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged content list with {Count} contents.",
                    result.TotalCount
                );

                return result.ToPagedContentResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedContentList");
                throw;
            }
        }
    }
}
