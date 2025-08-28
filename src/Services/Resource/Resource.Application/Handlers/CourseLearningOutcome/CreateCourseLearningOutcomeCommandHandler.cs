using MediatR;
using Resource.Application.Commands.CourseLearningOutcome;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.CourseLearningOutcome
{
    public class CreateCourseLearningOutcomeCommandHandler
        : IRequestHandler<CreateCourseLearningOutcomeCommand, CourseLearningOutcomeResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateCourseLearningOutcomeCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseLearningOutcomeResponse> Handle(
            CreateCourseLearningOutcomeCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var standard = new Domain.Entities.CourseLearningOutcome 
                { 
                    Name = request.Name, 
                    Description = request.Description,
                    CourseId = request.CourseId
                };

                await _unitOfWork.CourseLearningOutcomes.AddAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new CourseLearningOutcomeResponse() 
                { 
                    Id = standard.Id,
                    Name = standard.Name,
                    Description = standard.Description,
                    CourseId = standard.CourseId
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the CourseLearningOutcome: {ex.Message}",
                    ex
                );
            }
        }
    }
}
