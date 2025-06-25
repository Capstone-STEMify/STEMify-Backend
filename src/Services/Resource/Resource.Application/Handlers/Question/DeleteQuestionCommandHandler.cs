using MediatR;
using Resource.Application.Commands.Question;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Question
{
    public class DeleteQuestionCommandHandler : IRequestHandler<DeleteQuestionCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteQuestionCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var question = await _unitOfWork.Questions.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (question == null)
                    throw new KeyNotFoundException($"Question with ID {request.Id} not found.");

                await _unitOfWork.Questions.DeleteAsync(question, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the question: {ex.Message}",
                    ex
                );
            }
        }
    }
}
