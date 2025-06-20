using MediatR;
using Resource.Application.Commands.Category;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Category
{
    public class CreateCategoryCommandHandler
        : IRequestHandler<CreateCategoryCommand, CategoryResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateCategoryCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryResponse> Handle(
            CreateCategoryCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var category = new Domain.Entities.Category
                {
                    CategoryName = request.CategoryName,
                    Slug = request.Slug,
                };

                await _unitOfWork.Categories.AddAsync(category, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new CategoryResponse()
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName,
                    Slug = category.Slug,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the Category: {ex.Message}",
                    ex
                );
            }
        }
    }
}
