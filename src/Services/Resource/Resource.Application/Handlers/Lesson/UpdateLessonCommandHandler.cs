using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Lesson;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Courses;
using Resource.Application.Specifications.Lessons;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Lesson
{
    public class UpdateLessonCommandHandler : IRequestHandler<UpdateLessonCommand, LessonResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateLessonCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<LessonResponse> Handle(
            UpdateLessonCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new LessonByIdSpecification(request.Id);
                var lesson = await _unitOfWork.Lessons.FirstOrDefaultAsync(spec, cancellationToken);
                if (lesson == null)
                    return null;

                string imageUrl = lesson.ImageUrl;
                if (request.ImageBytes != null && request.ImageBytes.Length > 0)
                {
                    var uploadRequest = new UploadImageBytesRequest
                    {
                        FileBytes = request.ImageBytes,
                        FileName = $"{request.Title}-image",
                        ContentType = "image/jpeg",
                    };
                    imageUrl = await _cloudinaryService.UploadImageAsync(uploadRequest);
                }

                if (!string.IsNullOrEmpty(request.Description))
                    lesson.Description = request.Description;
                lesson.Status = (Domain.Enums.LessonStatus)(int)request.Status;
                if (!string.IsNullOrEmpty(request.Title))
                    lesson.Title = request.Title;
                if (request.OrderIndex.HasValue)
                    lesson.OrderIndex = request.OrderIndex.Value;
                lesson.ImageUrl = imageUrl;
                lesson.LastModifiedDate = DateTimeOffset.UtcNow;

                await _unitOfWork.Lessons.UpdateAsync(lesson, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new LessonResponse
                {
                    Id = lesson.Id,
                    Description = lesson.Description,
                    Duration = lesson.Duration,
                    Status = (LessonStatus)lesson.Status,
                    OrderIndex = lesson.OrderIndex,
                    CourseId = lesson.CourseId,
                    Title = lesson.Title,
                    ImageUrl = lesson.ImageUrl,
                    CreatedByUserId = lesson.CreatedByUserId.ToString(),
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        lesson.CreatedDate
                    ),
                    LastModifiedDate =
                        lesson.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                lesson.LastModifiedDate.Value
                            )
                            : null,
                    AgeRangeLabel = lesson.Course?.AgeRange?.AgeRangeLabel,
                };
                response.SectionIds.AddRange(
                    lesson.Sections?.Select(x => x.Id) ?? Enumerable.Empty<int>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the lesson: {ex.Message}",
                    ex
                );
            }
        }
    }
}
