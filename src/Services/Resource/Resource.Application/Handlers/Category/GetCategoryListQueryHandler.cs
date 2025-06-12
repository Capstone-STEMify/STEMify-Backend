using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Category;

namespace Resource.Application.Handlers.Category
{
    public class GetCategoryListQueryHandler : IRequestHandler<GetCategoryListQuery, List<Shared.Protos.Resource.Category>>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCategoryListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Category>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var categories = await _unitOfWork.Categories.GetAllAsync(cancellationToken: cancellationToken);
                return categories.Select(Category => new Shared.Protos.Resource.Category
                {
                    Id = Category.Id,
                    CategoryName = Category.CategoryName,
                    Slug = Category.Slug
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Category list: {ex.Message}", ex);
            }
        }
    }
}
