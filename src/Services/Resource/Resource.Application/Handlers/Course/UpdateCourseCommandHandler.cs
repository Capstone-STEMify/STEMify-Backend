using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Common.Interfaces;
using Shared.Helper;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateCourseCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(
            UpdateCourseCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var course = await _unitOfWork.Courses.FindByIdAsync(request.Id, cancellationToken);
                if (course == null)
                    return null;

                course.Title = request.Title;
                course.ImageUrl = request.ImageUrl;
                course.Slug = request.Slug;
                course.Description = request.Description;
                course.NumberOfSection = request.NumberOfSection;
                course.Duration = request.Duration;
                course.Status = (Domain.Enums.CourseStatus)(int)request.Status;
                course.IsPublic = request.IsPublic;
                course.LastModifiedDate = DateTimeOffset.UtcNow;

                await _unitOfWork.Courses.UpdateAsync(course, cancellationToken);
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
                    $"An error occurred while updating the course: {ex.Message}",
                    ex
                );
            }
        }
    }
}
