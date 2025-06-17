using Business.Extensions.Mapping;
using Business.Models.Category;
using CacheRedis.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.CategoryGrpcProxy;

namespace Business.BusinessServices.CategoryBusiness
{
    public class CategoryBusiness : ICategoryBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly ICategoryServiceProxy _courseServiceProxy;
        private readonly ILogger<CategoryBusiness> _logger;

        public CategoryBusiness(
            ICacheRedis cache,
            ICategoryServiceProxy courseServiceProxy,
            ILogger<CategoryBusiness> logger
        )
        {
            _cache = cache;
            _courseServiceProxy = courseServiceProxy;
            _logger = logger;
        }

        public async Task<CategoryResponse> GetCategoryByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Category_By_Id}{id}";
            CategoryResponse course = null;

            try
            {
                course = await _cache.GetAsync<CategoryResponse>(cacheKey);
                if (course != null)
                {
                    _logger.LogInformation("Returned course {CategoryId} from cache.", id);
                    return course;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for course {CategoryId}.",
                    id
                );
            }
            var courseGrpcResponse = await _courseServiceProxy.GetCategoryByIdAsync(id);
            course = courseGrpcResponse.ToCategoryResponse();

            if (course == null)
            {
                _logger.LogWarning("Category {CategoryId} not found.", id);
                throw new Exception("Category not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, course, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached course {CategoryId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache course {CategoryId}. Continuing without caching.",
                    id
                );
            }

            return course;
        }

        public async Task<List<CategoryResponse>> GetAllCategoriesAsync()
        {
            try
            {
                var result = await _courseServiceProxy.GetAllCategoriesAsync();
                _logger.LogInformation(
                    "Fetched {Count} categories from gRPC.",
                    result.Categories.Count
                );

                if (result.Categories.Count == 0)
                {
                    _logger.LogInformation("No categories found.");
                    return new List<CategoryResponse>();
                }

                var categories = result.Categories.Select(c => c.ToCategoryResponse()).ToList();

                return categories;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllCategoriesAsync");
                throw;
            }
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CategoryCreateRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Creating course with name: {CategoryName}",
                    request.CategoryName
                );
                var courseCreateRequest = request.ToCreateCategoryRequest();

                var result = await _courseServiceProxy.CreateCategoryAsync(courseCreateRequest);
                _logger.LogInformation("Created course {CategoryId}.", result.Id);

                var response = result.ToCategoryResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateCategoryAsync");
                throw;
            }
        }

        public async Task<CategoryResponse> UpdateCategoryAsync(
            int id,
            CategoryUpdateRequest request
        )
        {
            var courseUpdateRequest = request.ToUpdateCategoryRequest();
            courseUpdateRequest.Id = id;

            var updatedCategory = await _courseServiceProxy.UpdateCategoryAsync(
                courseUpdateRequest
            );
            _logger.LogInformation("Updated course {CategoryId} via gRPC.", updatedCategory.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Category_By_Id}{updatedCategory.Id}";
                await _cache.SetAsync(cacheKey, updatedCategory, TimeSpan.FromDays(1));
                _logger.LogInformation(
                    "Updated cache for course {CategoryId}.",
                    updatedCategory.Id
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for course {CategoryId}.",
                    updatedCategory.Id
                );
            }

            var response = updatedCategory.ToCategoryResponse();

            return response;
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _courseServiceProxy.DeleteCategoryAsync(id);
            _logger.LogInformation("Deleted course {CategoryId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Category_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for course {CategoryId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for course {CategoryId}.", id);
            }
        }

        public async Task<PageList<CategoryResponse>> GetPagedCategoryListAsync(
            CategoryParams request
        )
        {
            try
            {
                var pagedRequest = request.ToGetCategoriesRequest();
                var result = await _courseServiceProxy.GetPagedCategoryList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged course list with {Count} categories.",
                    result.TotalCount
                );

                return result.ToPagedCategoryResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedCategoryList");
                throw;
            }
        }
    }
}
