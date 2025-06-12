using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Category;

namespace Resource.Application.Handlers.Category
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Shared.Protos.Resource.Category>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCategoryByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Category> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.Categories.FindByIdAsync(request.Id, cancellationToken);
                if (category == null)
                    throw new KeyNotFoundException($"Category with ID {request.Id} not found.");

                return new Shared.Protos.Resource.Category()
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName,
                    Slug = category.Slug,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Category: {ex.Message}", ex);
            }
        }
    }
}
