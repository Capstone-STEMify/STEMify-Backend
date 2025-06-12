using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Category;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Category
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Shared.Protos.Resource.Category>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public CreateCategoryCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Category> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var category = new Domain.Entities.Category
                {
                    CategoryName = request.CategoryName,
                    Slug = request.Slug,
                };

                await _unitOfWork.Repository<Domain.Entities.Category, int>().CreateAsync(category);
                await _unitOfWork.CommitAsync();

                return new Shared.Protos.Resource.Category()
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName,
                    Slug = category.Slug
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while creating the Category: {ex.Message}", ex);
            }
        }
    }
}
