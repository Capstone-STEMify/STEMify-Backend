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
                if (request.Status.HasValue)
                    course.Status = (Domain.Enums.CourseStatus)(int)request.Status;
                course.LastModifiedDate = DateTimeOffset.UtcNow;

                // Update Course Skills
                if (request.SkillIds != null && request.SkillIds.Any())
                {
                    var skillsToRemove = course
                    .CourseSkills.Where(cs => !request.SkillIds.Contains(cs.SkillId))
                    .ToList();

                    foreach (var skill in skillsToRemove)
                        course.CourseSkills.Remove(skill);

                    foreach (var skillId in request.SkillIds)
                    {
                        if (!course.CourseSkills.Any(cs => cs.SkillId == skillId))
                            course.CourseSkills.Add(
                                new Domain.Entities.CourseSkill { SkillId = skillId }
                            );
                    }
                }

                // --- Update CourseCategories ---
                if (request.CategoryIds != null && request.CategoryIds.Any())
                {
                    var categoriesToRemove = course
                    .CourseCategories.Where(cc => !request.CategoryIds.Contains(cc.CategoryId))
                    .ToList();

                    foreach (var category in categoriesToRemove)
                        course.CourseCategories.Remove(category);

                    foreach (var categoryId in request.CategoryIds)
                    {
                        if (!course.CourseCategories.Any(cc => cc.CategoryId == categoryId))
                            course.CourseCategories.Add(
                                new Domain.Entities.CourseCategory { CategoryId = categoryId }
                            );
                    }
                }

                // --- Update CourseStandards ---
                if (request.StandardIds != null && request.StandardIds.Any())
                {
                    var standardsToRemove = course
                    .CourseStandards.Where(cs => !request.StandardIds.Contains(cs.StandardId))
                    .ToList();

                    foreach (var standard in standardsToRemove)
                        course.CourseStandards.Remove(standard);

                    foreach (var standardId in request.StandardIds)
                    {
                        if (!course.CourseStandards.Any(cs => cs.StandardId == standardId))
                            course.CourseStandards.Add(
                                new Domain.Entities.CourseStandard { StandardId = standardId }
                            );
                    }
                }    
                    
                await _unitOfWork.Courses.UpdateAsync(course, cancellationToken);

                if(request.Status.HasValue && currentStatus == Domain.Enums.CourseStatus.InReview)
                {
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
                    Title = updatedCourse.Title,
                    ImageUrl = updatedCourse.ImageUrl,
                    Slug = updatedCourse.Slug,
                    Description = updatedCourse.Description,
                    NumberOfSection = updatedCourse.NumberOfSection,
                    Duration = updatedCourse.Duration,
                    Status = (CourseStatus)course.Status,
                    IsPublic = updatedCourse.IsPublic,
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

                response.CategoryNames.AddRange(
                    updatedCourse
                        .CourseCategories?.Where(cc =>
                            cc.Category != null && !string.IsNullOrEmpty(cc.Category.CategoryName)
                        )
                        .Select(cc => cc.Category.CategoryName) ?? Enumerable.Empty<string>()
                );

                response.SkillNames.AddRange(
                    updatedCourse
                        .CourseSkills?.Where(cc =>
                            cc.Skill != null && !string.IsNullOrEmpty(cc.Skill.SkillName)
                        )
                        .Select(cc => cc.Skill.SkillName) ?? Enumerable.Empty<string>()
                );

                response.StandardNames.AddRange(
                    updatedCourse
                        .CourseStandards?.Where(cc =>
                            cc.Standard != null && !string.IsNullOrEmpty(cc.Standard.StandardName)
                        )
                        .Select(cc => cc.Standard.StandardName) ?? Enumerable.Empty<string>()
                );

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
