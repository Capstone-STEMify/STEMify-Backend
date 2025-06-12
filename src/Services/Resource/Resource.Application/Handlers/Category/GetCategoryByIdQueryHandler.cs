using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Queries.Category;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Category
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Shared.Protos.Resource.Category>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetCategoryByIdQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Category> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.Repository<Domain.Entities.Category, int>().GetByIdAsync(request.Id);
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
