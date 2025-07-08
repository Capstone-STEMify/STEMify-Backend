using System.Linq.Expressions;
using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Quiz;
using Resource.Application.Specifications.Quizzes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Quiz
{
    public class QueryQuizzesQueryHandler : IRequestHandler<QueryQuizzesQuery, PagedQuizList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryQuizzesQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedQuizList> Handle(
            QueryQuizzesQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var filter = new QuizParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    Status = request.Status,
                    SectionId = request.SectionId,
                    CreatedByUserId = request.CreatedByUserId,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Quiz, bool>> predicate = c =>
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.Title.ToLower().Contains(filter.Search)
                    )
                    && (!filter.Status.HasValue || c.Status == filter.Status.Value)
                    && (!filter.SectionId.HasValue || c.SectionId == filter.SectionId.Value)
                    && (
                        string.IsNullOrEmpty(filter.CreatedByUserId)
                        || c.CreatedByUserId == filter.CreatedByUserId
                    );

                Expression<Func<Domain.Entities.Quiz, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "title" => c => c.Title,
                        "createddate" => c => c.CreatedDate,
                        _ => c => c.CreatedDate,
                    };

                var paged = await _unitOfWork.Quizzes.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedQuizList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages,
                };

                foreach (var quiz in paged.Items)
                {
                    var quizResponse = new QuizResponse
                    {
                        Id = quiz.Id,
                        TotalMarks = quiz.TotalMarks,
                        PassingMarks = quiz.PassingMarks,
                        Duration = quiz.Duration,
                        Status = (QuizStatus)quiz.Status,
                        Title = quiz.Title,
                        CreatedByUserId = quiz.CreatedByUserId.ToString(),
                        SectionId = quiz.SectionId,
                        CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                            quiz.CreatedDate
                        ),
                        LastModifiedDate =
                            quiz.LastModifiedDate != null
                                ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                    quiz.LastModifiedDate.Value
                                )
                                : null,
                    };
                    quizResponse.QuestionIds.AddRange(
                        quiz.Questions?.Select(x => x.Id) ?? Enumerable.Empty<int>()
                    );

                    response.Quizzes.Add(quizResponse);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the quiz list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
