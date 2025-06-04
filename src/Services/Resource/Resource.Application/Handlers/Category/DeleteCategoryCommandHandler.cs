using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Category;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Category
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> _repo;

        public DeleteCategoryCommandHandler(IRepositoryBaseAsync<Domain.Entities.Category, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _repo.GetByIdAsync(request.Id);
                if (category == null)
                    throw new KeyNotFoundException($"Category with ID {request.Id} not found.");

                await _repo.DeleteAsync(category);
                await _repo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the Category: {ex.Message}", ex);
            }
        }
    }
}
