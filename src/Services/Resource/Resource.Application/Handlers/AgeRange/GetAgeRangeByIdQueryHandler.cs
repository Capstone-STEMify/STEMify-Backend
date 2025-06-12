using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.AgeRange;

namespace Resource.Application.Handlers.AgeRange
{
    public class GetAgeRangeByIdQueryHandler : IRequestHandler<GetAgeRangeByIdQuery, Shared.Protos.Resource.AgeRange>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetAgeRangeByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.AgeRange> Handle(GetAgeRangeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _unitOfWork.AgeRanges.FindByIdAsync(request.Id, cancellationToken);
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
