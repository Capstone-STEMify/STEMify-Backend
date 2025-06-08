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

        public async Task<Category> GetCategoryByIdAsync(int CategoryId)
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

        public async Task<Category> CreateCategoryAsync(CreateCategoryRequest request)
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

        public async Task<Category> UpdateCategoryAsync(UpdateCategoryRequest request)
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

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _categoryClient.ListCategoriesAsync(request);
                return response.Categories.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Categories: {ex.Message}", ex);
            }

        }
    }
}