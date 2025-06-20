using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Lesson;
using Resource.Application.Specifications.Lessons;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.Lesson
{
    public class QueryLessonsQueryHandler : IRequestHandler<QueryLessonsQuery, PagedLessonList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryLessonsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedLessonList> Handle(QueryLessonsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = new LessonParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    Status = request.Status,
                    CourseId = request.CourseId,
                    CreatedByUserId = request.CreatedByUserId,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Lesson, bool>> predicate = c =>
                    (string.IsNullOrEmpty(filter.Search) || c.Description.ToLower().Contains(filter.Search) || c.Title.ToLower().Contains(filter.Search)) &&
                    (!filter.Status.HasValue || c.Status == filter.Status.Value) &&
                    (!filter.CourseId.HasValue || c.CourseId == filter.CourseId.Value) &&
                    (string.IsNullOrEmpty(filter.CreatedByUserId) || c.CreatedByUserId == filter.CreatedByUserId);

                Expression<Func<Domain.Entities.Lesson, object>>? sortExpression = request.OrderBy?.ToLower() switch
                {
                    "orderindex" => c => c.OrderIndex,
                    _ => c => c.OrderIndex
                };

                var paged = await _unitOfWork.Lessons.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedLessonList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages
                };

                foreach (var lesson in paged.Items)
                {
                    var lessonResponse = new LessonResponse
                    {
                        Id = lesson.Id,
                        Description = lesson.Description,
                        Duration = lesson.Duration,
                        Status = (LessonStatus)lesson.Status,
                        OrderIndex = lesson.OrderIndex,
                        Title = lesson.Title,
                        ImageUrl = lesson.ImageUrl,
                        CreatedByUserId = lesson.CreatedByUserId.ToString(),
                        CourseId = lesson.CourseId,
                        CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(lesson.CreatedDate),
                        LastModifiedDate = lesson.LastModifiedDate != null
                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(lesson.LastModifiedDate.Value)
                        : null,
                    };
                    lessonResponse.SectionIds.AddRange(lesson.Sections?.Select(x => x.Id) ?? Enumerable.Empty<int>());

                    response.Lessons.Add(lessonResponse);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the lesson list: {ex.Message}", ex);
            }
        }
    }
}