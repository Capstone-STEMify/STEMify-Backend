using MediatR;
using Resource.Application.Commands.Question;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Question
{
    public class CreateQuestionCommandHandler
        : IRequestHandler<CreateQuestionCommand, QuestionResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateQuestionCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuestionResponse> Handle(
            CreateQuestionCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var question = new Domain.Entities.Question
                {
                    QuestionType = (Resource.Domain.Enums.QuestionType)request.QuestionType,
                    Content = request.Content,
                    OrderIndex = request.OrderIndex,
                    QuizId = request.QuizId,
                };

                await _unitOfWork.Questions.AddAsync(question, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new QuestionResponse
                {
                    Id = question.Id,
                    OrderIndex = question.OrderIndex,
                    Content = question.Content,
                    QuestionType = (Shared.Protos.Resource.QuestionType)question.QuestionType,
                    QuizId = question.QuizId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the question: {ex.Message}",
                    ex
                );
            }
        }
    }
}
