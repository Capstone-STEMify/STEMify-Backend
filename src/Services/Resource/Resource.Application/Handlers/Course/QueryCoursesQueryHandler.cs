using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Course;
using Resource.Application.Specifications.Courses;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.Course
{
    public class QueryCoursesQueryHandler : IRequestHandler<QueryCoursesQuery, PagedCourseList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryCoursesQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedCourseList> Handle(QueryCoursesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = new CourseParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    CreatedByUserId = request.CreatedByUserId,
                    Status = request.Status,
                    IsPublic = request.IsPublic
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Course, bool>> predicate = c =>
                    (string.IsNullOrEmpty(filter.Search) || c.Title.ToLower().Contains(filter.Search) || c.Description.ToLower().Contains(filter.Search)) &&
                    (!filter.Status.HasValue || c.Status == filter.Status.Value) &&
                    (string.IsNullOrEmpty(filter.CreatedByUserId) || c.CreatedByUserId == filter.CreatedByUserId) &&
                    (!filter.IsPublic.HasValue || c.IsPublic == filter.IsPublic.Value);

                Expression<Func<Domain.Entities.Course, object>>? sortExpression = request.OrderBy?.ToLower() switch
                {
                    "title" => c => c.Title,
                    "createddate" => c => c.CreatedDate,
                    "lastmodifieddate" => c => c.LastModifiedDate ?? DateTime.MinValue,
                    _ => c => c.CreatedDate
                };

                var paged = await _unitOfWork.Courses.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedCourseList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages
                };

                foreach (var course in paged.Items)
                {
                    var courseResponse = new CourseResponse
                    {
                        Id = course.Id,
                        Title = course.Title,
                        ImageUrl = course.ImageUrl,
                        Slug = course.Slug,
                        Description = course.Description,
                        NumberOfSection = course.NumberOfSection,
                        Duration = course.Duration,
                        Status = (CourseStatus)course.Status,
                        DownloadCount = course.DownloadCount,
                        IsPublic = course.IsPublic,
                        CreatedByUserId = course.CreatedByUserId,
                        CreatedDate = course.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss.fffffzzz"),
                        LastModifiedDate = course.LastModifiedDate?.ToString("yyyy-MM-dd HH:mm:ss.fffffzzz"),
                    };
                    courseResponse.CategoryIds.AddRange(course.CourseCategories?.Select(x => x.CategoryId.ToString()) ?? Enumerable.Empty<string>());
                    courseResponse.AgeRangeIds.AddRange(course.CourseAgeRanges?.Select(x => x.AgeRangeId.ToString()) ?? Enumerable.Empty<string>());
                    courseResponse.SkillIds.AddRange(course.CourseSkills?.Select(x => x.SkillId.ToString()) ?? Enumerable.Empty<string>());
                    courseResponse.StandardIds.AddRange(course.CourseStandards?.Select(x => x.StandardId.ToString()) ?? Enumerable.Empty<string>());

                    response.Courses.Add(courseResponse);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the course list: {ex.Message}", ex);
            }
        }
    }
}