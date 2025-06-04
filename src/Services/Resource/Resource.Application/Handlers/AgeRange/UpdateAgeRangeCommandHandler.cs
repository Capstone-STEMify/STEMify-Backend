using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.AgeRange;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.AgeRange
{
    public class UpdateAgeRangeCommandHandler : IRequestHandler<UpdateAgeRangeCommand, Shared.Protos.Resource.AgeRange>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> _repo;

        public UpdateAgeRangeCommandHandler(IRepositoryBaseAsync<Domain.Entities.AgeRange, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.AgeRange> Handle(UpdateAgeRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _repo.GetByIdAsync(request.Id);
                if (ageRange == null) return null;

                ageRange.AgeRangeLabel = request.AgeRangeLabel;
                ageRange.MaxAge = request.MaxAge;
                ageRange.MinAge = request.MinAge;

                await _repo.UpdateAsync(ageRange);
                await _repo.SaveChangesAsync();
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
                throw new ApplicationException($"An error occurred while updating the AgeRange: {ex.Message}", ex);
            }
        }
    }
}
