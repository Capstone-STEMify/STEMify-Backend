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

        public async Task<CourseList> Handle(
            GetCourseListQuery request,
            CancellationToken cancellationToken
        )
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
                        CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                            course.CreatedDate
                        ),
                        LastModifiedDate =
                            course.LastModifiedDate != null
                                ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                    course.LastModifiedDate.Value
                                )
                                : null,
                    };
                    response.SkillIds.AddRange(
                        course.CourseSkills?.Select(x => x.SkillId) ?? Enumerable.Empty<int>()
                    );
                    response.CategoryIds.AddRange(
                        course.CourseCategories?.Select(x => x.CategoryId)
                            ?? Enumerable.Empty<int>()
                    );
                    response.StandardIds.AddRange(
                        course.CourseStandards?.Select(x => x.StandardId) ?? Enumerable.Empty<int>()
                    );
                    response.AgeRangeIds.AddRange(
                        course.CourseAgeRanges?.Select(x => x.AgeRangeId) ?? Enumerable.Empty<int>()
                    );
                    list.Courses.Add(response);
                }

                return list;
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
