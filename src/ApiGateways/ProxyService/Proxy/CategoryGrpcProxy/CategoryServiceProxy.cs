using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.CategoryGrpcProxy
{
    public class CategoryServiceProxy : BaseProxy, ICategoryServiceProxy
    {
        private readonly CategoryService.CategoryServiceClient _categoryClient;

        public CategoryServiceProxy(CategoryService.CategoryServiceClient categoryClient)
            : base(typeof(CategoryServiceProxy))
        {
            _categoryClient =
                categoryClient ?? throw new ArgumentNullException(nameof(categoryClient));
        }

        public async Task<CategoryResponse> GetCategoryByIdAsync(int categoryId)
        {
            var request = new GetCategoryRequest { Id = categoryId };
            var response = await _categoryClient.GetCategoryAsync(request);

            return response;
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
        {
            var response = await _categoryClient.CreateCategoryAsync(request);

            return response;
        }

        public async Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request)
        {
            var response = await _categoryClient.UpdateCategoryAsync(request);

            return response;
        }

        public async Task DeleteCategoryAsync(int categoryId)
        {
            var request = new DeleteCategoryRequest { Id = categoryId };

            await _categoryClient.DeleteCategoryAsync(request);
        }

        public async Task<CategoryList> GetAllCategoriesAsync()
        {
            var request = new Empty();
            var response = await _categoryClient.ListCategoriesAsync(request);

            return response;
        }

        public async Task<PagedCategoryList> GetPagedCategoryList(QueryCategoriesRequest request)
        {
            var response = await _categoryClient.QueryCategoriesAsync(request);

            return response;
        }
    }
}
