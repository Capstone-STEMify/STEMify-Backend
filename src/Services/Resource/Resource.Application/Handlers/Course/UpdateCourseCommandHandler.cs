using Contracts.Abstractions.Services;
using EventBus.Messages;
using EventBus.Messages.Resource;
using MassTransit;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Courses;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IPublishEndpoint _publishEndpoint;

        public UpdateCourseCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService,
            IPublishEndpoint publishEndpoint
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<CourseResponse> Handle(
            UpdateCourseCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CourseByIdSpecification(request.Id);
                var course = await _unitOfWork.Courses.FirstOrDefaultAsync(spec, cancellationToken);
                if (course == null)
                    return null;
                var currentStatus = course.Status;

                string imageUrl = course.ImageUrl;
                if (request.ImageBytes != null && request.ImageBytes.Length > 0)
                {
                    var uploadRequest = new UploadImageBytesRequest
                    {
                        FileBytes = request.ImageBytes,
                        FileName = $"{request.Slug}-image",
                        ContentType = "image/jpeg",
                    };
                    imageUrl = await _cloudinaryService.UploadImageAsync(uploadRequest);
                }

                course.ImageUrl = imageUrl;
                if (!string.IsNullOrEmpty(request.Title))
                    course.Title = request.Title;
                if (!string.IsNullOrEmpty(request.Slug))
                    course.Slug = request.Slug;
                if (!string.IsNullOrEmpty(request.Description))
                    course.Description = request.Description;
                if (!string.IsNullOrEmpty(request.Code))
                    course.Code = request.Code;
                if (!string.IsNullOrEmpty(request.StudentTasks))
                    course.StudentTasks = request.StudentTasks;
                if (!string.IsNullOrEmpty(request.Prerequisites))
                    course.Prerequisites = request.Prerequisites;
                if (request.Level.HasValue)
                    course.Level = (Domain.Enums.CourseLevel)(int)request.Level;
                if (request.Status.HasValue)
                    course.Status = (Domain.Enums.CourseStatus)(int)request.Status;
                course.LastModifiedDate = DateTimeOffset.UtcNow;

                await _unitOfWork.Courses.UpdateAsync(course, cancellationToken);

                if (request.Status.HasValue && currentStatus == Domain.Enums.CourseStatus.Pending)
                {
                    course.ReviewedAt = DateTime.UtcNow;
                    // publish event to message queue
                    var courseUpdated = new CourseUpdatedEvent
                    {
                        Id = course.Id,
                        Title = course.Title,
                        Status = course.Status.ToString(),
                        CreatedByUserId = course.CreatedByUserId.ToString(),
                    };
                    await _publishEndpoint.Publish(courseUpdated);
                }

                // Save changes to the database
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var updatedCourse = await _unitOfWork.Courses.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (updatedCourse == null)
                    return null;

                var response = new CourseResponse
                {
                    Id = updatedCourse.Id,
                    Code = updatedCourse.Code,
                    Title = updatedCourse.Title,
                    ImageUrl = updatedCourse.ImageUrl,
                    Slug = updatedCourse.Slug,
                    Description = updatedCourse.Description,
                    Prerequisites = updatedCourse.Prerequisites,
                    StudentTasks = updatedCourse.StudentTasks,
                    Duration = updatedCourse.Duration,
                    Status = (CourseStatus)course.Status,
                    Level = (CourseLevel)course.Level,
                    CreatedByUserId = updatedCourse.CreatedByUserId.ToString(),
                    AgeRangeId = updatedCourse.AgeRangeId,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        updatedCourse.CreatedDate
                    ),
                    LastModifiedDate =
                        updatedCourse.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                updatedCourse.LastModifiedDate.Value
                            )
                            : null,
                    AgeRangeLabel = updatedCourse.AgeRange?.AgeRangeLabel,
                };

                response.LessonIds.AddRange(
                    updatedCourse.Lessons?.Select(l => l.Id) ?? Enumerable.Empty<int>()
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
