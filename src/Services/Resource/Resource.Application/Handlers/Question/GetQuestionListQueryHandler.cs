using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Extensions.Mapping;
using Resource.Application.Queries.Question;
using Resource.Application.Specifications.Questions;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Question
{
    public class GetQuestionListQueryHandler : IRequestHandler<GetQuestionListQuery, QuestionList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetQuestionListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuestionList> Handle(
            GetQuestionListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new QuestionWithIncludesSpecification();
                var questions = await _unitOfWork.Questions.GetAllAsync(spec, cancellationToken);

                var list = new QuestionList();
                foreach (var question in questions)
                {
                    var response = new QuestionResponse
                    {
                        Id = question.Id,
                        QuestionType = (Shared.Protos.Resource.QuestionType)question.QuestionType,
                        OrderIndex = question.OrderIndex,
                        Content = question.Content,
                        QuizId = question.QuizId,
                    };

                    response.Answers.AddRange(
                        question.Answers?.Select(x => x.ToGrpcAnswerDTO())
                            ?? Enumerable.Empty<AnswerDTO>()
                    );

                    list.Questions.Add(response);
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the question list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
