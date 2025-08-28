using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.CourseLearningOutcome;
using Resource.Application.Specifications.CourseLearningOutcomes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.CourseLearningOutcome
{
    public class GetCourseLearningOutcomeByIdQueryHandler
        : IRequestHandler<GetCourseLearningOutcomeByIdQuery, CourseLearningOutcomeResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCourseLearningOutcomeByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseLearningOutcomeResponse> Handle(
            GetCourseLearningOutcomeByIdQuery request,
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
                    throw new KeyNotFoundException($"CourseLearningOutcome with ID {request.Id} not found.");

                var response = new CourseLearningOutcomeResponse()
                {
                    Id = standard.Id,
                    Description = standard.Description,
                    Name = standard.Name,
                    CourseId = standard.CourseId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the CourseLearningOutcome: {ex.Message}",
                    ex
                );
            }
        }
    }
}
