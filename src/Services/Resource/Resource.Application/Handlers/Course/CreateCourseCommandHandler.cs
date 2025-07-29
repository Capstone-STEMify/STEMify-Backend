using Contracts.Abstractions.Services;
using EventBus.Messages.Resource;
using MassTransit;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Common.Interfaces;
using Resource.Application.Common.Interfaces.Cache;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;
        //private readonly IUserCacheService _userCache;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateCourseCommandHandler(
            IResourceUnitOfWork unitOfWork,
            IPublishEndpoint publishEndpoint,
            ICloudinaryService cloudinaryService
            //IUserCacheService userCache
        )
        {
            _unitOfWork = unitOfWork;
            _publishEndpoint = publishEndpoint;
            _cloudinaryService = cloudinaryService;
            //_userCache = userCache;
        }

        public async Task<CourseResponse> Handle(
            CreateCourseCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                //var isTeacher = await _authenServiceClient.IsUserInRoleAsync(request.CreatedByUserId, "Teacher");
                //if (!isTeacher)
                //{
                //    throw new UnauthorizedAccessException("User is not a teacher or does not exist.");
                //}

                // Validate the student exists
               //await _userCache.GetByIdAsync(Guid.Parse(request.CreatedByUserId), cancellationToken);

                string imageUrl = "";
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

                var course = new Domain.Entities.Course
                {
                    Title = request.Title,
                    ImageUrl = imageUrl,
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = (Domain.Enums.CourseStatus)(int)request.Status,
                    IsPublic = request.IsPublic,
                    CreatedByUserId = request.CreatedByUserId,
                    AgeRangeId = request.AgeRangeId,
                    CourseSkills = request
                        .SkillIds.Select(skillId => new Domain.Entities.CourseSkill
                        {
                            SkillId = skillId,
                        })
                        .ToList(),
                    CourseCategories = request
                        .CategoryIds.Select(categoryId => new Domain.Entities.CourseCategory
                        {
                            CategoryId = categoryId,
                        })
                        .ToList(),
                    CourseStandards = request
                        .StandardIds.Select(standardId => new Domain.Entities.CourseStandard
                        {
                            StandardId = standardId,
                        })
                        .ToList(),
                };

                await _unitOfWork.Courses.AddAsync(course, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _publishEndpoint.Publish(
                    new CourseCreatedEvent
                    {
                        CourseId = course.Id,
                        Title = course.Title,
                        CreatedByUserId = course.CreatedByUserId,
                    },
                    cancellationToken
                );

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
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        course.CreatedDate
                    ),
                    LastModifiedDate =
                        course.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                course.LastModifiedDate.Value
                            )
                            : null,
                    AgeRangeId = course.AgeRangeId,
                };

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
