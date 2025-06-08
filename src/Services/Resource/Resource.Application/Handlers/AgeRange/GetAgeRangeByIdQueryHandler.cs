using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Queries.AgeRange;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.AgeRange
{
    public class GetAgeRangeByIdQueryHandler : IRequestHandler<GetAgeRangeByIdQuery, Shared.Protos.Resource.AgeRange>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> _repo;

        public GetAgeRangeByIdQueryHandler(IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.AgeRange> Handle(GetAgeRangeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _repo.GetByIdAsync(request.Id);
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
