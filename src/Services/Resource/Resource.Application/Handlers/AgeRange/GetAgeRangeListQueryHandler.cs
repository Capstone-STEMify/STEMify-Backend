using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.AgeRange;

namespace Resource.Application.Handlers.AgeRange
{
    public class GetAgeRangeListQueryHandler : IRequestHandler<GetAgeRangeListQuery, List<Shared.Protos.Resource.AgeRange>>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetAgeRangeListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.AgeRange>> Handle(GetAgeRangeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRanges = await _unitOfWork.AgeRanges.GetAllAsync(cancellationToken: cancellationToken);
                return ageRanges.Select(AgeRange => new Shared.Protos.Resource.AgeRange
                {
                    Id = AgeRange.Id,
                    AgeRangeLabel = AgeRange.AgeRangeLabel,
                    MaxAge = AgeRange.MaxAge,
                    MinAge = AgeRange.MinAge
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the AgeRange list: {ex.Message}", ex);
            }
        }
    }
}
