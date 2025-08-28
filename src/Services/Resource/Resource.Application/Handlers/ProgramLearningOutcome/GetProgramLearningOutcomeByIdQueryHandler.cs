using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.ProgramLearningOutcome;
using Resource.Application.Specifications.ProgramLearningOutcomes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.ProgramLearningOutcome
{
    public class GetProgramLearningOutcomeByIdQueryHandler
        : IRequestHandler<GetProgramLearningOutcomeByIdQuery, ProgramLearningOutcomeResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetProgramLearningOutcomeByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProgramLearningOutcomeResponse> Handle(
            GetProgramLearningOutcomeByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new ProgramLearningOutcomeByIdSpecification(request.Id);
                var standard = await _unitOfWork.ProgramLearningOutcomes.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );

                if (standard == null)
                    throw new KeyNotFoundException($"ProgramLearningOutcome with ID {request.Id} not found.");

                var response = new ProgramLearningOutcomeResponse()
                {
                    Id = standard.Id,
                    Description = standard.Description,
                    Name = standard.Name,
                    CurriculumId = standard.CurriculumId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the ProgramLearningOutcome: {ex.Message}",
                    ex
                );
            }
        }
    }
}
