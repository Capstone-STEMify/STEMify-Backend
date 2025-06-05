using Contracts.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Queries.AgeRange;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.AgeRange
{
    public class GetAgeRangeListQueryHandler : IRequestHandler<GetAgeRangeListQuery, List<Shared.Protos.Resource.AgeRange>>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> _repo;

        public GetAgeRangeListQueryHandler(IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<List<Shared.Protos.Resource.AgeRange>> Handle(GetAgeRangeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRanges = await _repo.FindAll().ToListAsync(cancellationToken);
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
