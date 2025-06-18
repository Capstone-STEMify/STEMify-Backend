using MediatR;
using Resource.Application.Commands.Category;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Categories;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Category
{
    public class UpdateCategoryCommandHandler
        : IRequestHandler<UpdateCategoryCommand, CategoryResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateCategoryCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryResponse> Handle(
            UpdateCategoryCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CategoryByIdSpecification(request.Id);
                var category = await _unitOfWork.Categories.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (category == null)
                    return null;

                category.CategoryName = request.CategoryName;
                category.Slug = request.Slug;

                await _unitOfWork.Categories.UpdateAsync(category, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new CategoryResponse()
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName,
                    Slug = category.Slug,
                };
                response.CourseIds.AddRange(
                    category.CourseCategories?.Select(x => x.CourseId.ToString())
                        ?? Enumerable.Empty<string>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the Category: {ex.Message}",
                    ex
                );
            }
        }
    }
}
