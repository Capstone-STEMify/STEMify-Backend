using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Queries.AgeRange;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.AgeRange
{
    public class GetAgeRangeByIdQueryHandler : IRequestHandler<GetAgeRangeByIdQuery, Shared.Protos.Resource.AgeRange>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetAgeRangeByIdQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.AgeRange> Handle(GetAgeRangeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _unitOfWork.Repository<Domain.Entities.AgeRange, int>().GetByIdAsync(request.Id);
                if (ageRange == null)
                    throw new KeyNotFoundException($"AgeRange with ID {request.Id} not found.");

                return new Shared.Protos.Resource.AgeRange()
                {
                    Id = ageRange.Id,
                    AgeRangeLabel = ageRange.AgeRangeLabel,
                    MaxAge = ageRange.MaxAge,
                    MinAge = ageRange.MinAge
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the AgeRange: {ex.Message}", ex);
            }
        }
    }
}
