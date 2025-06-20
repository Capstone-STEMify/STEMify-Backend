using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Question;
using Resource.Application.Specifications.Questions;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.Question
{
    public class QueryQuestionsQueryHandler : IRequestHandler<QueryQuestionsQuery, PagedQuestionList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryQuestionsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedQuestionList> Handle(QueryQuestionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = new QuestionParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    QuizId = request.QuizId,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Question, bool>> predicate = c =>
                    (string.IsNullOrEmpty(filter.Search) || c.Content.ToLower().Contains(filter.Search)) &&
                    (!filter.QuizId.HasValue || c.QuizId == filter.QuizId.Value);

                Expression<Func<Domain.Entities.Question, object>>? sortExpression = request.OrderBy?.ToLower() switch
                {
                    "orderindex" => c => c.OrderIndex,
                    _ => c => c.OrderIndex
                };

                var paged = await _unitOfWork.Questions.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedQuestionList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages
                };

                foreach (var question in paged.Items)
                {
                    var questionResponse = new QuestionResponse
                    {
                        Id = question.Id,
                        QuestionType = (Shared.Protos.Resource.QuestionType)question.QuestionType,
                        OrderIndex = question.OrderIndex,
                        Content = question.Content,
                        QuizId = question.QuizId,
                    };
                    questionResponse.AnswerIds.AddRange(question.Answers?.Select(x => x.Id) ?? Enumerable.Empty<int>());

                    response.Questions.Add(questionResponse);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the question list: {ex.Message}", ex);
            }
        }
    }
}