using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Course;
using Resource.Application.Specifications.Courses;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseListQueryHandler : IRequestHandler<GetCourseListQuery, CourseList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCourseListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseList> Handle(GetCourseListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new CourseWithIncludesSpecification();
                var courses = await _unitOfWork.Courses.GetAllAsync(spec, cancellationToken);

                var list = new CourseList();
                foreach (var course in courses)
                {
                    var response = new CourseResponse
                    {
                        Id = course.Id,
                        Title = course.Title,
                        ImageUrl = course.ImageUrl,
                        Slug = course.Slug,
                        Description = course.Description,
                        NumberOfSection = course.NumberOfSection,
                        Duration = course.Duration,
                        Status = (CourseStatus)course.Status,
                        IsPublic = course.IsPublic,
                        CreatedByUserId = course.CreatedByUserId,
                        CreatedDate = course.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss.fffffzzz"),
                        LastModifiedDate = course.LastModifiedDate.HasValue ? course.LastModifiedDate.Value.ToString("yyyy-MM-dd HH:mm:ss.fffffzzz") : null
                    };
                    response.SkillIds.AddRange(course.CourseSkills?.Select(x => x.SkillId.ToString()) ?? Enumerable.Empty<string>());
                    response.CategoryIds.AddRange(course.CourseCategories?.Select(x => x.CategoryId.ToString()) ?? Enumerable.Empty<string>());
                    response.StandardIds.AddRange(course.CourseStandards?.Select(x => x.StandardId.ToString()) ?? Enumerable.Empty<string>());
                    response.AgeRangeIds.AddRange(course.CourseAgeRanges?.Select(x => x.AgeRangeId.ToString()) ?? Enumerable.Empty<string>());
                    list.Courses.Add(response);
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the course list: {ex.Message}", ex);
            }
        }
    }
}
