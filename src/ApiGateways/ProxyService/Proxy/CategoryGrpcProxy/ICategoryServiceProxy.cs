using Shared.Protos.Resource;

namespace ProxyService.Proxy.CategoryGrpcProxy
{
    public interface ICategoryServiceProxy
    {
        Task<Category> GetCategoryByIdAsync(int categoryId);
        Task<Category> CreateCategoryAsync(CreateCategoryRequest request);
        Task<Category> UpdateCategoryAsync(UpdateCategoryRequest request);
        Task DeleteCategoryAsync(int categoryId);
        Task<List<Category>> GetAllCategoriesAsync();
    }
}
