using MediatR;
using Resource.Application.Commands.AgeRange;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.AgeRange
{
    public class UpdateAgeRangeCommandHandler
        : IRequestHandler<UpdateAgeRangeCommand, AgeRangeResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateAgeRangeCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AgeRangeResponse> Handle(
            UpdateAgeRangeCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var ageRange = await _unitOfWork.AgeRanges.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (ageRange == null)
                    return null;

                ageRange.AgeRangeLabel = request.AgeRangeLabel;
                ageRange.MaxAge = request.MaxAge;
                ageRange.MinAge = request.MinAge;

                await _unitOfWork.AgeRanges.UpdateAsync(ageRange, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new AgeRangeResponse()
                {
                    Id = ageRange.Id,
                    AgeRangeLabel = ageRange.AgeRangeLabel,
                    MaxAge = ageRange.MaxAge,
                    MinAge = ageRange.MinAge,
                };
                response.CourseIds.AddRange(
                    ageRange.CourseAgeRanges?.Select(x => x.CourseId.ToString())
                        ?? Enumerable.Empty<string>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the AgeRange: {ex.Message}",
                    ex
                );
            }
        }
    }
}
