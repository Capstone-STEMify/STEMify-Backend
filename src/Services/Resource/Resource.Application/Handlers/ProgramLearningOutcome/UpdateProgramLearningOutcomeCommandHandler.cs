using MediatR;
using Resource.Application.Commands.ProgramLearningOutcome;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.ProgramLearningOutcomes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.ProgramLearningOutcome
{
    public class UpdateProgramLearningOutcomeCommandHandler
        : IRequestHandler<UpdateProgramLearningOutcomeCommand, ProgramLearningOutcomeResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateProgramLearningOutcomeCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProgramLearningOutcomeResponse> Handle(
            UpdateProgramLearningOutcomeCommand request,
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
                    return null;

                if(!string.IsNullOrEmpty(request.Name))
                    standard.Name = request.Name;
                if (!string.IsNullOrEmpty(request.Description))
                    standard.Description = request.Description;

                await _unitOfWork.ProgramLearningOutcomes.UpdateAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new ProgramLearningOutcomeResponse()
                {
                    Id = standard.Id,
                    Name = standard.Name,
                    Description = standard.Description,
                    CurriculumId = standard.CurriculumId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the ProgramLearningOutcome: {ex.Message}",
                    ex
                );
            }
        }
    }
}
