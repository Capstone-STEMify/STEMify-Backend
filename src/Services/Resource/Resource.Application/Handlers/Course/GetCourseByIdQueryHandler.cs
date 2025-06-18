using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Course;
using Resource.Application.Specifications.Courses;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCourseByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(
            GetCourseByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CourseByIdSpecification(request.Id);
                var course = await _unitOfWork.Courses.FirstOrDefaultAsync(spec, cancellationToken);

                if (course == null)
                    throw new KeyNotFoundException($"Course with ID {request.Id} not found.");

                var response = new CourseResponse
                {
                    Id = course.Id,
                    Title = course.Title,
                    ImageUrl = course.ImageUrl,
                    Slug = course.Slug,
                    Description = course.Description,
                    NumberOfSection = course.NumberOfSection,
                    DownloadCount = course.DownloadCount,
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
                    course.CourseSkills?.Select(cs => cs.SkillId) ?? Enumerable.Empty<int>()
                );
                response.CategoryIds.AddRange(
                    course.CourseCategories?.Select(cc => cc.CategoryId) ?? Enumerable.Empty<int>()
                );
                response.StandardIds.AddRange(
                    course.CourseStandards?.Select(cs => cs.StandardId) ?? Enumerable.Empty<int>()
                );
                response.AgeRangeIds.AddRange(
                    course.CourseAgeRanges?.Select(ca => ca.AgeRangeId) ?? Enumerable.Empty<int>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the course: {ex.Message}",
                    ex
                );
            }
        }
    }
}
