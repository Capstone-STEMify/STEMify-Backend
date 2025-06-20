using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Category;
using Resource.Application.Specifications.Categories;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Category
{
    public class GetCategoryListQueryHandler : IRequestHandler<GetCategoryListQuery, CategoryList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCategoryListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryList> Handle(
            GetCategoryListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CategoryWithIncludesSpecification();
                var categories = await _unitOfWork.Categories.GetAllAsync(spec, cancellationToken);

                var categoryList = new CategoryList();
                foreach (var category in categories)
                {
                    var response = new CategoryResponse
                    {
                        Id = category.Id,
                        CategoryName = category.CategoryName,
                        Slug = category.Slug,
                    };
                    response.CourseIds.AddRange(
                        category.CourseCategories?.Select(x => x.CourseId.ToString())
                            ?? Enumerable.Empty<string>()
                    );
                    categoryList.Categories.Add(response);
                }

                return categoryList;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Category list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
