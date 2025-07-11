using System.Linq.Expressions;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Extensions.Mapping;
using Resource.Application.Queries.Course;
using Resource.Application.Specifications.Courses;
using Resource.Domain.Entities;
using Shared.Enums;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class QueryCoursesQueryHandler : IRequestHandler<QueryCoursesQuery, PagedCourseList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryCoursesQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedCourseList> Handle(
            QueryCoursesQuery request,
            CancellationToken cancellationToken
        )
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
                    IsPublic = request.IsPublic,
                    AgeRangeId = request.AgeRangeId,
                    Duration = request.Duration,
                    CategoryId = request.CategoryId,
                    SkillId = request.SkillId,
                    StandardId = request.StandardId,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Course, bool>> predicate = c =>
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.Title.ToLower().Contains(filter.Search)
                        || c.Description.ToLower().Contains(filter.Search)
                    )
                    && (!filter.Status.HasValue || c.Status == filter.Status.Value)
                    && (
                        string.IsNullOrEmpty(filter.CreatedByUserId)
                        || c.CreatedByUserId == filter.CreatedByUserId
                    )
                    && (!filter.AgeRangeId.HasValue || c.AgeRangeId == filter.AgeRangeId.Value)
                    && (!filter.IsPublic.HasValue || c.IsPublic == filter.IsPublic.Value)
                    && (!filter.Duration.HasValue || c.Duration <= filter.Duration.Value)
                    && (
                        !filter.CategoryId.HasValue
                        || c.CourseCategories.Any(cc => cc.CategoryId == filter.CategoryId.Value)
                    )
                    && (
                        !filter.SkillId.HasValue
                        || c.CourseSkills.Any(cs => cs.SkillId == filter.SkillId.Value)
                    )
                    && (
                        !filter.StandardId.HasValue
                        || c.CourseStandards.Any(cs => cs.StandardId == filter.StandardId.Value)
                    );

                Expression<Func<Domain.Entities.Course, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "title" => c => c.Title,
                        "createddate" => c => c.CreatedDate,
                        "lastmodifieddate" => c => c.LastModifiedDate ?? DateTime.MinValue,
                        "duration" => c => c.Duration,
                        "downloadcount" => c => c.DownloadCount,
                        _ => c => c.CreatedDate,
                    };

                bool descending = request.SortDirection == Shared.Enums.SortDirection.Desc;

                var paged = await _unitOfWork.Courses.GetByPageFilter(
                    pageRequest,
                    query =>
                        query
                            .Include(c => c.AgeRange)
                            .Include(c => c.CourseSkills)
                            .ThenInclude(cs => cs.Skill)
                            .Include(c => c.CourseCategories)
                            .ThenInclude(cc => cc.Category)
                            .Include(c => c.CourseStandards)
                            .ThenInclude(cs => cs.Standard)
                            .Select(course => new Models.Course.CourseResponse
                            {
                                Id = course.Id,
                                Title = course.Title,
                                ImageUrl = course.ImageUrl,
                                Slug = course.Slug,
                                Description = course.Description,
                                NumberOfSection = course.NumberOfSection,
                                Duration = course.Duration,
                                Status = course.Status,
                                DownloadCount = course.DownloadCount,
                                IsPublic = course.IsPublic,
                                CreatedByUserId = course.CreatedByUserId,
                                AgeRangeId = course.AgeRangeId,
                                CreatedDate = course.CreatedDate,
                                LastModifiedDate = course.LastModifiedDate,
                                AgeRangeLabel =
                                    course.AgeRange != null
                                        ? course.AgeRange.AgeRangeLabel
                                        : string.Empty,
                                CategoryNames = course
                                    .CourseCategories.Where(cc => cc.Category != null)
                                    .Select(cc => cc.Category.CategoryName)
                                    .ToList(),
                                SkillNames = course
                                    .CourseSkills.Where(cs => cs.Skill != null)
                                    .Select(cs => cs.Skill.SkillName)
                                    .ToList(),
                                StandardNames = course
                                    .CourseStandards.Where(cs => cs.Standard != null)
                                    .Select(cs => cs.Standard.StandardName)
                                    .ToList(),
                                LessonIds =
                                    course.Lessons != null
                                        ? course.Lessons.Select(s => s.Id).ToList()
                                        : new List<int>(),
                            }),
                    sortExpression: sortExpression,
                    descending: descending,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                return paged.ToGrpcPagedCourseList(x => x.ToGrpcCourseResponse());
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the course list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
