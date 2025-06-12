using Contracts.Abstractions.Persistence;
using Infrastructure.Common;
using MediatR;
using Resource.Application.Commands.AgeRange;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.AgeRange
{
    public class CreateAgeRangeCommandHandler : IRequestHandler<CreateAgeRangeCommand, Shared.Protos.Resource.AgeRange>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public CreateAgeRangeCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.AgeRange> Handle(CreateAgeRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = new Domain.Entities.AgeRange
                {
                    AgeRangeLabel = request.AgeRangeLabel,
                    MinAge = request.MinAge,
                    MaxAge = request.MaxAge,
                };

                await _unitOfWork.Repository<Domain.Entities.AgeRange, int>().CreateAsync(ageRange);
                await _unitOfWork.CommitAsync();

                return new Shared.Protos.Resource.AgeRange()
                {
                    Id = ageRange.Id,
                    AgeRangeLabel = ageRange.AgeRangeLabel,
                    MinAge = ageRange.MinAge,
                    MaxAge = ageRange.MaxAge
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while creating the AgeRange: {ex.Message}", ex);
            }
        }
    }
}
