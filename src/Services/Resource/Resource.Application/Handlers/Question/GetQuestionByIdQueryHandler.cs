using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Extensions.Mapping;
using Resource.Application.Queries.Question;
using Resource.Application.Specifications.Questions;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Question
{
    public class GetQuestionByIdQueryHandler
        : IRequestHandler<GetQuestionByIdQuery, QuestionResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetQuestionByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuestionResponse> Handle(
            GetQuestionByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new QuestionByIdSpecification(request.Id);
                var question = await _unitOfWork.Questions.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );

                if (question == null)
                    throw new KeyNotFoundException($"Question with ID {request.Id} not found.");

                var response = new QuestionResponse
                {
                    Id = question.Id,
                    OrderIndex = question.OrderIndex,
                    QuestionType = (Shared.Protos.Resource.QuestionType)question.QuestionType,
                    Content = question.Content,
                    QuizId = question.QuizId,
                };

                response.Answers.AddRange(
                    question.Answers?.Select(x => x.ToGrpcAnswerDTO())
                        ?? Enumerable.Empty<AnswerDTO>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the question: {ex.Message}",
                    ex
                );
            }
        }
    }
}
