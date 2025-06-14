using CacheRedis.Cache;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.CategoryGrpcProxy;
using Shared.Protos.Resource;

namespace Business.BusinessServices.CategoryBusiness
{
    public class CategoryBusiness : ICategoryBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly ICategoryServiceProxy _categoryServiceProxy;
        private readonly ILogger<CategoryBusiness> _logger;

        public CategoryBusiness(
            ICacheRedis cache,
            ICategoryServiceProxy categoryServiceProxy,
            ILogger<CategoryBusiness> logger)
        {
            _cache = cache;
            _categoryServiceProxy = categoryServiceProxy;
            _logger = logger;
        }

        public async Task<CategoryResponse> GetCategoryByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Category_By_Id}{id}";
            CategoryResponse category = null;

            try
            {
                category = await _cache.GetAsync<CategoryResponse>(cacheKey);
                if (category != null)
                {
                    _logger.LogInformation("Returned category {CategoryId} from cache.", id);
                    return category;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis unavailable or failed on GetAsync for category {CategoryId}.", id);
            }

            category = await _categoryServiceProxy.GetCategoryByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning("Category {CategoryId} not found.", id);
                throw new Exception("Category not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, category, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached category {CategoryId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to cache category {CategoryId}. Continuing without caching.", id);
            }

            return category;
        }

        public async Task<CategoryList> GetAllCategoriesAsync()
        {
            try
            {
                var result = await _categoryServiceProxy.GetAllCategoriesAsync();
                _logger.LogInformation("Fetched {Count} categories from gRPC.", result.Categories.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllCategoriesAsync");
                throw;
            }
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
        {
            try
            {
                var result = await _categoryServiceProxy.CreateCategoryAsync(request);
                _logger.LogInformation("Created category {CategoryId}.", result.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateCategoryAsync");
                throw;
            }
        }

        public async Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request)
        {
            var updatedCategory = await _categoryServiceProxy.UpdateCategoryAsync(request);
            _logger.LogInformation("Updated category {CategoryId} via gRPC.", updatedCategory.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Category_By_Id}{updatedCategory.Id}";
                await _cache.SetAsync(cacheKey, updatedCategory, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for category {CategoryId}.", updatedCategory.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update cache for category {CategoryId}.", updatedCategory.Id);
            }

            return updatedCategory;
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _categoryServiceProxy.DeleteCategoryAsync(id);
            _logger.LogInformation("Deleted category {CategoryId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Category_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for category {CategoryId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for category {CategoryId}.", id);
            }
        }

        public async Task<PagedCategoryList> GetPagedCategoryListAsync(QueryCategoriesRequest request)
        {
            try
            {
                var result = await _categoryServiceProxy.GetPagedCategoryList(request);
                _logger.LogInformation("Fetched {Count} categories with pagination from gRPC.", result.Categories.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedCategoryListAsync");
                throw;
            }
        }
    }
}