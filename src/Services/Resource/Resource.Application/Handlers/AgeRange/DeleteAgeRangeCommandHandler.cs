using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.AgeRange;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.AgeRange
{
    public class DeleteAgeRangeCommandHandler : IRequestHandler<DeleteAgeRangeCommand>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> _repo;

        public DeleteAgeRangeCommandHandler(IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task Handle(DeleteAgeRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _repo.GetByIdAsync(request.Id);
                if (ageRange == null)
                    throw new KeyNotFoundException($"AgeRange with ID {request.Id} not found.");

                await _repo.DeleteAsync(ageRange);
                await _repo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the AgeRange: {ex.Message}", ex);
            }
        }
    }
}
