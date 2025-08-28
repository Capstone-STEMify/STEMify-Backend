using MediatR;
using Resource.Application.Commands.CourseLearningOutcome;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.CourseLearningOutcomes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.CourseLearningOutcome
{
    public class UpdateCourseLearningOutcomeCommandHandler
        : IRequestHandler<UpdateCourseLearningOutcomeCommand, CourseLearningOutcomeResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateCourseLearningOutcomeCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseLearningOutcomeResponse> Handle(
            UpdateCourseLearningOutcomeCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CourseLearningOutcomeByIdSpecification(request.Id);
                var standard = await _unitOfWork.CourseLearningOutcomes.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (standard == null)
                    return null;

                if(!string.IsNullOrEmpty(request.Name))
                    standard.Name = request.Name;
                if (!string.IsNullOrEmpty(request.Description))
                    standard.Description = request.Description;

                await _unitOfWork.CourseLearningOutcomes.UpdateAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new CourseLearningOutcomeResponse()
                {
                    Id = standard.Id,
                    Name = standard.Name,
                    Description = standard.Description,
                    CourseId = standard.CourseId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the CourseLearningOutcome: {ex.Message}",
                    ex
                );
            }
        }
    }
}
