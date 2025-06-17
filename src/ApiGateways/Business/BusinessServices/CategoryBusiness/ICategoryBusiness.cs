using Business.Models.Category;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.CategoryBusiness
{
    public interface ICategoryBusiness
    {
        Task<CategoryResponse> GetCategoryByIdAsync(int categoryId);
        Task<List<CategoryResponse>> GetAllCategoriesAsync();
        Task<CategoryResponse> CreateCategoryAsync(CategoryCreateRequest request);
        Task<CategoryResponse> UpdateCategoryAsync(int id, CategoryUpdateRequest request);
        Task DeleteCategoryAsync(int id);
        Task<PageList<CategoryResponse>> GetPagedCategoryListAsync(CategoryParams request);
    }
}
