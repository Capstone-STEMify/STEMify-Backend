using Shared.Protos.Resource;

namespace Business.BusinessServices.CategoryBusiness
{
    public interface ICategoryBusiness
    {
        Task<CategoryResponse> GetCategoryByIdAsync(int categoryId);
        Task<CategoryList> GetAllCategoriesAsync();
        Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);
        Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request);
        Task DeleteCategoryAsync(int id);
        Task<PagedCategoryList> GetPagedCategoryListAsync(QueryCategoriesRequest request);
    }
}
