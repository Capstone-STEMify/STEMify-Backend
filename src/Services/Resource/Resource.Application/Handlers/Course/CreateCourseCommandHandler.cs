using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateCourseCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(
            CreateCourseCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var course = new Domain.Entities.Course
                {
                    Title = request.Title,
                    ImageUrl = request.ImageUrl,
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = (Domain.Enums.CourseStatus)(int)request.Status,
                    IsPublic = request.IsPublic,
                    CreatedByUserId = request.CreatedByUserId,
                };

                await _unitOfWork.Courses.AddAsync(course, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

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
                    course.CourseCategories?.Select(x => x.CategoryId) ?? Enumerable.Empty<int>()
                );
                response.StandardIds.AddRange(
                    course.CourseStandards?.Select(x => x.StandardId) ?? Enumerable.Empty<int>()
                );
                response.AgeRangeIds.AddRange(
                    course.CourseAgeRanges?.Select(x => x.AgeRangeId) ?? Enumerable.Empty<int>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the course: {ex.Message}",
                    ex
                );
            }
        }
    }
}
