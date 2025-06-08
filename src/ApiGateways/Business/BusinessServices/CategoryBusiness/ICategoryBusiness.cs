using CacheRedis.Cache;
using Shared.Protos.Resource;

namespace Business.BusinessServices.CategoryBusiness
{
    public interface ICategoryBusiness
    {
        Task<Category> GetCategoryByIdAsync(int categoryId);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category> CreateCategoryAsync(CreateCategoryRequest request);
        Task<Category> UpdateCategoryAsync(UpdateCategoryRequest request);
        Task DeleteCategoryAsync(int id);
    }
}
