using Contracts.Abstractions.Services;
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

        public UpdateCourseCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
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

                course.Title = request.Title;
                course.ImageUrl = imageUrl;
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
                    CreatedByUserId = course.CreatedByUserId.ToString(),
                    AgeRangeId = course.AgeRangeId,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        course.CreatedDate
                    ),
                    LastModifiedDate =
                        course.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                course.LastModifiedDate.Value
                            )
                            : null,
                    AgeRangeLabel = course.AgeRange?.AgeRangeLabel,
                };

                response.CategoryNames.AddRange(
                    course
                        .CourseCategories?.Where(cc =>
                            cc.Category != null && !string.IsNullOrEmpty(cc.Category.CategoryName)
                        )
                        .Select(cc => cc.Category.CategoryName) ?? Enumerable.Empty<string>()
                );

                response.SkillNames.AddRange(
                    course
                        .CourseSkills?.Where(cc =>
                            cc.Skill != null && !string.IsNullOrEmpty(cc.Skill.SkillName)
                        )
                        .Select(cc => cc.Skill.SkillName) ?? Enumerable.Empty<string>()
                );

                response.StandardNames.AddRange(
                    course
                        .CourseStandards?.Where(cc =>
                            cc.Standard != null && !string.IsNullOrEmpty(cc.Standard.StandardName)
                        )
                        .Select(cc => cc.Standard.StandardName) ?? Enumerable.Empty<string>()
                );

                response.LessonIds.AddRange(
                    course.Lessons?.Select(l => l.Id) ?? Enumerable.Empty<int>()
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
