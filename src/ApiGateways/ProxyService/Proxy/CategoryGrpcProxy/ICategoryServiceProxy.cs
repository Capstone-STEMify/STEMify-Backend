using Shared.Protos.Resource;

namespace ProxyService.Proxy.CategoryGrpcProxy
{
    public interface ICategoryServiceProxy
    {
        Task<CategoryResponse> GetCategoryByIdAsync(int categoryId);
        Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);
        Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request);
        Task DeleteCategoryAsync(int categoryId);
        Task<CategoryList> GetAllCategoriesAsync();
        Task<PagedCategoryList> GetPagedCategoryList(QueryCategoriesRequest request);
    }
}
