using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Standard
{
    public class DeleteStandardCommandHandler : IRequestHandler<DeleteStandardCommand>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> _repo;

        public DeleteStandardCommandHandler(IRepositoryBaseAsync<Domain.Entities.Standard, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task Handle(DeleteStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _repo.GetByIdAsync(request.Id);
                if (standard == null)
                    throw new KeyNotFoundException($"Standard with ID {request.Id} not found.");

                await _repo.DeleteAsync(standard);
                await _repo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the Standard: {ex.Message}", ex);
            }
        }
    }
}
