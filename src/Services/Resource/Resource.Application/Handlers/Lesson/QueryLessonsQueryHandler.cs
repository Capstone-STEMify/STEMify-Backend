using System.Linq.Expressions;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Extensions.Mapping;
using Resource.Application.Queries.Lesson;
using Resource.Application.Specifications.Lessons;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Lesson
{
    public class QueryLessonsQueryHandler : IRequestHandler<QueryLessonsQuery, PagedLessonList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryLessonsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedLessonList> Handle(
            QueryLessonsQuery request,
            CancellationToken cancellationToken
        )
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
                    Duration = request.Duration,
                    AgeRangeId = request.AgeRangeId,
                    CategoryId = request.CategoryId,
                    SkillId = request.SkillId,
                    StandardId = request.StandardId,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Lesson, bool>> predicate = c =>
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.Description.ToLower().Contains(filter.Search)
                        || c.Title.ToLower().Contains(filter.Search)
                    )
                    && (!filter.Status.HasValue || c.Status == filter.Status.Value)
                    && (!filter.CourseId.HasValue || c.CourseId == filter.CourseId.Value)
                    && (!filter.Duration.HasValue || c.Duration <= filter.Duration.Value)
                    && (
                        string.IsNullOrEmpty(filter.CreatedByUserId)
                        || c.CreatedByUserId == filter.CreatedByUserId
                    )
                    && (
                        !filter.AgeRangeId.HasValue
                        || c.Course.AgeRangeId == filter.AgeRangeId.Value
                    )
                    && (
                        !filter.CategoryId.HasValue
                        || c.Course.CourseCategories.Any(cc =>
                            cc.CategoryId == filter.CategoryId.Value
                        )
                    )
                    && (
                        !filter.SkillId.HasValue
                        || c.Course.CourseSkills.Any(cs => cs.SkillId == filter.SkillId.Value)
                    )
                    && (
                        !filter.StandardId.HasValue
                        || c.Course.CourseStandards.Any(cs =>
                            cs.StandardId == filter.StandardId.Value
                        )
                    );

                Expression<Func<Domain.Entities.Lesson, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "orderindex" => c => c.OrderIndex,
                        "duration" => c => c.Duration,
                        "title" => c => c.Title,
                        "createddate" => c => c.CreatedDate,
                        "lastmodifieddate" => c => c.LastModifiedDate ?? DateTime.MinValue,
                        _ => c => c.OrderIndex,
                    };

                bool descending = request.SortDirection == Shared.Enums.SortDirection.Desc;

                var paged = await _unitOfWork.Lessons.GetByPageFilter(
                    pageRequest,
                    query =>
                        query
                            .Include(c => c.Sections)
                            .Include(c => c.Course)
                            .ThenInclude(c => c.AgeRange)
                            .Include(c => c.Course)
                            .ThenInclude(c => c.CourseSkills)
                            .ThenInclude(c => c.Skill)
                            .Include(c => c.Course)
                            .ThenInclude(c => c.CourseCategories)
                            .ThenInclude(c => c.Category)
                            .Include(c => c.Course)
                            .ThenInclude(c => c.CourseStandards)
                            .ThenInclude(c => c.Standard)
                            .Select(lesson => new Models.Lesson.LessonResponse
                            {
                                Id = lesson.Id,
                                Title = lesson.Title,
                                ImageUrl = lesson.ImageUrl,
                                Description = lesson.Description,
                                Duration = lesson.Duration,
                                OrderIndex = lesson.OrderIndex,
                                Status = lesson.Status,
                                CreatedByUserId = lesson.CreatedByUserId,
                                CourseId = lesson.CourseId,
                                CreatedDate = lesson.CreatedDate,
                                LastModifiedDate = lesson.LastModifiedDate,
                                SectionIds =
                                    lesson.Sections != null
                                        ? lesson.Sections.Select(s => s.Id).ToList()
                                        : new List<int>(),
                                AgeRangeLabel =
                                    lesson.Course.AgeRange != null
                                        ? lesson.Course.AgeRange.AgeRangeLabel
                                        : string.Empty,
                                CategoryNames = lesson
                                    .Course.CourseCategories.Where(cc => cc.Category != null)
                                    .Select(cc => cc.Category.CategoryName)
                                    .ToList(),
                                SkillNames = lesson
                                    .Course.CourseSkills.Where(cs => cs.Skill != null)
                                    .Select(cs => cs.Skill.SkillName)
                                    .ToList(),
                                StandardNames = lesson
                                    .Course.CourseStandards.Where(cs => cs.Standard != null)
                                    .Select(cs => cs.Standard.StandardName)
                                    .ToList(),
                            }),
                    sortExpression: sortExpression,
                    descending: descending,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                return paged.ToGrpcPagedLessonList(x => x.ToGrpcLessonResponse());
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the lesson list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
