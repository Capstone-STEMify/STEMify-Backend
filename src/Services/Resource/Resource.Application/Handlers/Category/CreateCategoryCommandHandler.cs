using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Category;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Category
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Shared.Protos.Resource.Category>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> _repo;

        public CreateCategoryCommandHandler(IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> repo)
        {
            _repo = repo;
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

                await _repo.CreateAsync(category);
                await _repo.SaveChangesAsync();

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
