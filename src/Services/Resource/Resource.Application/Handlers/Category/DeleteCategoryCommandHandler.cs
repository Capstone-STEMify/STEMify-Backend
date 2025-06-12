using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Category;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Category
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public DeleteCategoryCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var category = await _unitOfWork.Repository<Domain.Entities.Category, int>().GetByIdAsync(request.Id);
                if (category == null)
                    throw new KeyNotFoundException($"Category with ID {request.Id} not found.");

                await _unitOfWork.Repository<Domain.Entities.Category, int>().DeleteAsync(category);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the Category: {ex.Message}", ex);
            }
        }
    }
}
