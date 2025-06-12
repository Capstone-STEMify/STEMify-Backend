using Contracts.Abstractions.Persistence;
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
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public UpdateAgeRangeCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.AgeRange> Handle(UpdateAgeRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ageRange = await _unitOfWork.Repository<Domain.Entities.AgeRange, int>().GetByIdAsync(request.Id);
                if (ageRange == null) return null;

                ageRange.AgeRangeLabel = request.AgeRangeLabel;
                ageRange.MaxAge = request.MaxAge;
                ageRange.MinAge = request.MinAge;

                await _unitOfWork.Repository<Domain.Entities.AgeRange, int>().UpdateAsync(ageRange);
                await _unitOfWork.CommitAsync();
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
