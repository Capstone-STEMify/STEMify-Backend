using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.AgeRange;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.AgeRange
{
    public class DeleteAgeRangeCommandHandler : IRequestHandler<DeleteAgeRangeCommand>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public DeleteAgeRangeCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteAgeRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _unitOfWork.Repository<Domain.Entities.AgeRange, int>().GetByIdAsync(request.Id);
                if (ageRange == null)
                    throw new KeyNotFoundException($"AgeRange with ID {request.Id} not found.");

                await _unitOfWork.Repository<Domain.Entities.AgeRange, int>().DeleteAsync(ageRange);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the AgeRange: {ex.Message}", ex);
            }
        }
    }
}
