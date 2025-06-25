using System.Linq.Expressions;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Extensions.Mapping;
using Resource.Application.Queries.Question;
using Resource.Application.Specifications.Questions;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Question
{
    public class QueryQuestionsQueryHandler
        : IRequestHandler<QueryQuestionsQuery, PagedQuestionList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryQuestionsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedQuestionList> Handle(
            QueryQuestionsQuery request,
            CancellationToken cancellationToken
        )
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
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.Content.ToLower().Contains(filter.Search)
                    ) && (!filter.QuizId.HasValue || c.QuizId == filter.QuizId.Value);

                Expression<Func<Domain.Entities.Question, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "orderindex" => c => c.OrderIndex,
                        _ => c => c.OrderIndex,
                    };

                var paged = await _unitOfWork.Questions.GetByPageFilter(
                    pageRequest,
                    query =>
                        query
                            .Include(c => c.Answers)
                            .Select(question => new Models.Question.QuestionResponse
                            {
                                Id = question.Id,
                                QuestionType = question.QuestionType,
                                OrderIndex = question.OrderIndex,
                                Content = question.Content,
                                QuizId = question.QuizId,
                                Answers = question
                                    .Answers.Select(a => new Models.Answer.AnswerResponse
                                    {
                                        Id = a.Id,
                                        Content = a.Content,
                                        IsCorrect = a.IsCorrect,
                                        QuestionId = a.QuestionId,
                                    })
                                    .ToList(),
                            }),
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                return paged.ToGrpcPagedQuestionList(x => x.ToGrpcQuestionResponse());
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
