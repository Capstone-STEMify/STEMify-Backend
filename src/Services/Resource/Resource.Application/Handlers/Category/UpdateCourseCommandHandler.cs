using MediatR;
using Resource.Application.Commands.Category;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Category
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Shared.Protos.Resource.Category>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateCategoryCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Category> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.Categories.FindByIdAsync(request.Id, cancellationToken);
                if (category == null) return null;

                category.CategoryName = request.CategoryName;
                category.Slug = request.Slug;

                await _unitOfWork.Categories.UpdateAsync(category, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new Shared.Protos.Resource.Category()
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName,
                    Slug = category.Slug,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while updating the Category: {ex.Message}", ex);
            }
        }
    }
}
