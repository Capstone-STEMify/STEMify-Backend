using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;

namespace ProxyService.Proxy.CategoryGrpcProxy
{
    public class CategoryServiceProxy : BaseProxy, ICategoryServiceProxy
    {
        private readonly CategoryService.CategoryServiceClient _categoryClient;

        public CategoryServiceProxy(
            CategoryService.CategoryServiceClient CategoryClient)
            : base(typeof(CategoryServiceProxy))
        {
            _categoryClient = CategoryClient ?? throw new ArgumentNullException(nameof(CategoryClient));
        }

        public async Task<CategoryResponse> GetCategoryByIdAsync(int CategoryId)
        {
            try
            {
                var request = new GetCategoryRequest { Id = CategoryId };
                var response = await _categoryClient.GetCategoryAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Category with ID {CategoryId}: {ex.Message}", ex);
            }
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
        {
            try
            {
                var response = await _categoryClient.CreateCategoryAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Category: {ex.Message}", ex);
            }
        }

        public async Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request)
        {
            try
            {
                var response = await _categoryClient.UpdateCategoryAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating Category: {ex.Message}", ex);
            }
        }

        public async Task DeleteCategoryAsync(int CategoryId)
        {
            try
            {
                var request = new DeleteCategoryRequest { Id = CategoryId };
                await _categoryClient.DeleteCategoryAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Category with ID {CategoryId}: {ex.Message}", ex);
            }
        }

        public async Task<CategoryList> GetAllCategoriesAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _categoryClient.ListCategoriesAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Categories: {ex.Message}", ex);
            }
        }

        public async Task<PagedCategoryList> GetPagedCategoryList(QueryCategoriesRequest request)
        {
            try
            {
                var response = await _categoryClient.QueryCategoriesAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paged Categories: {ex.Message}", ex);
            }
        }
    }
}