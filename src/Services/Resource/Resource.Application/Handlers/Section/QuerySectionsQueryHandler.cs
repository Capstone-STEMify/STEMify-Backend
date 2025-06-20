using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Section;
using Resource.Application.Specifications.Sections;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.Section
{
    public class QuerySectionsQueryHandler : IRequestHandler<QuerySectionsQuery, PagedSectionList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QuerySectionsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedSectionList> Handle(QuerySectionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = new SectionParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    Status = request.Status,
                    LessonId = request.LessonId,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Section, bool>> predicate = c =>
                    (string.IsNullOrEmpty(filter.Search) || c.Description.ToLower().Contains(filter.Search)) &&
                    (!filter.Status.HasValue || c.Status == filter.Status.Value) &&
                    (!filter.LessonId.HasValue || c.LessonId == filter.LessonId.Value);

                Expression<Func<Domain.Entities.Section, object>>? sortExpression = request.OrderBy?.ToLower() switch
                {
                    "orderindex" => c => c.OrderIndex,
                    _ => c => c.OrderIndex
                };

                var paged = await _unitOfWork.Sections.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedSectionList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages
                };

                foreach (var section in paged.Items)
                {
                    var sectionResponse = new SectionResponse
                    {
                        Id = section.Id,
                        Description = section.Description,
                        Duration = section.Duration,
                        Status = (SectionStatus)section.Status,
                        OrderIndex = section.OrderIndex,
                        LessonId = section.LessonId,
                    };
                    sectionResponse.QuizIds.AddRange(section.Quizzes?.Select(x => x.Id) ?? Enumerable.Empty<int>());
                    sectionResponse.ContentIds.AddRange(section.Contents?.Select(x => x.Id) ?? Enumerable.Empty<int>());

                    response.Sections.Add(sectionResponse);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the section list: {ex.Message}", ex);
            }
        }
    }
}