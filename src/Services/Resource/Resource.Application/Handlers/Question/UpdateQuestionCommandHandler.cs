using MediatR;
using Resource.Application.Commands.Question;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Question
{
    public class UpdateQuestionCommandHandler : IRequestHandler<UpdateQuestionCommand, QuestionResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateQuestionCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuestionResponse> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var question = await _unitOfWork.Questions.FindByIdAsync(request.Id, cancellationToken);
                if (question == null) return null;

                question.QuestionType = (Domain.Enums.QuestionType)request.QuestionType;
                question.Content = request.Content;
                question.OrderIndex = request.OrderIndex;

                await _unitOfWork.Questions.UpdateAsync(question, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new QuestionResponse
                {
                    Id = question.Id,
                    QuestionType = (Shared.Protos.Resource.QuestionType)question.QuestionType,
                    Content = question.Content,
                    QuizId = question.QuizId,
                    OrderIndex = question.OrderIndex,
                };
                response.AnswerIds.AddRange(question.Answers?.Select(x => x.Id) ?? Enumerable.Empty<int>());

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while updating the question: {ex.Message}", ex);
            }
        }
    }
}
