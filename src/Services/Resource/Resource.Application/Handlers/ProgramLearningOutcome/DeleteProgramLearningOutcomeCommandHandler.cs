using MediatR;
using Resource.Application.Commands.ProgramLearningOutcome;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.ProgramLearningOutcome
{
    public class DeleteProgramLearningOutcomeCommandHandler : IRequestHandler<DeleteProgramLearningOutcomeCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteProgramLearningOutcomeCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteProgramLearningOutcomeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _unitOfWork.ProgramLearningOutcomes.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (standard == null)
                    throw new KeyNotFoundException($"ProgramLearningOutcome with ID {request.Id} not found.");

                await _unitOfWork.ProgramLearningOutcomes.DeleteAsync(standard, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the ProgramLearningOutcome: {ex.Message}",
                    ex
                );
            }
        }
    }
}
