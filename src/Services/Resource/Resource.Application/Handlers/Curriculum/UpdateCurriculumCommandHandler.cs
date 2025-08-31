using Contracts.Abstractions.Services;
using EventBus.Messages.Resource;
using MassTransit;
using MediatR;
using Resource.Application.Commands.Curriculum;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Curriculums;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Curriculum
{
    public class UpdateCurriculumCommandHandler : IRequestHandler<UpdateCurriculumCommand, CurriculumResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IPublishEndpoint _publishEndpoint;

        public UpdateCurriculumCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService,
            IPublishEndpoint publishEndpoint
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<CurriculumResponse> Handle(
            UpdateCurriculumCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CurriculumByIdSpecification(request.Id);
                var curriculum = await _unitOfWork.Curriculums.FirstOrDefaultAsync(spec, cancellationToken);
                if (curriculum == null)
                    return null;
                var currentStatus = curriculum.Status;

                // Check for duplicate code if code is being updated
                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    !string.Equals(curriculum.Code, request.Code, StringComparison.OrdinalIgnoreCase))
                {
                    var codeExists = await _unitOfWork.Curriculums.AnyAsync(
                        c => c.Id != curriculum.Id && c.Code.ToLower() == request.Code.ToLower(),
                        cancellationToken
                    );
                    if (codeExists)
                    {
                        throw new ApplicationException($"Curriculum code '{request.Code}' already exists.");
                    }
                }

                await UpdateCurriculumFieldsAsync(curriculum, request, cancellationToken);

                // If the curriculum is being published/reviewed, update all lessons to published/reviewed status
                //if (request.Status.HasValue)
                //{
                //    await UpdateLessonStatusesAsync(curriculum.Id, currentStatus, request.Status.Value, cancellationToken);
                //}

                if (request.Status.HasValue && currentStatus == Domain.Enums.CurriculumStatus.Approved)
                {
                    curriculum.ApprovedAt = DateTime.UtcNow;
                    // publish event to message queue
                    var curriculumUpdated = new CurriculumUpdatedEvent
                    {
                        Id = curriculum.Id,
                        Title = curriculum.Title,
                        Status = curriculum.Status.ToString(),
                        CreatedByUserId = curriculum.CreatedByUserId.ToString(),
                    };
                    await _publishEndpoint.Publish(curriculumUpdated);
                }

                // Save changes to the database
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var updatedCurriculum = await _unitOfWork.Curriculums.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                return updatedCurriculum != null ? MapToResponse(updatedCurriculum) : null;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the curriculum: {ex.Message}",
                    ex
                );
            }
        }

        private async Task UpdateCurriculumFieldsAsync(
            Domain.Entities.Curriculum curriculum,
            UpdateCurriculumCommand request,
            CancellationToken cancellationToken)
        {
            if (request.ImageBytes != null && request.ImageBytes.Length > 0)
            {
                var uploadRequest = new UploadImageBytesRequest
                {
                    FileBytes = request.ImageBytes,
                    FileName = $"{request.Title}-image",
                    ContentType = "image/jpeg",
                };
                curriculum.ImageUrl = await _cloudinaryService.UploadImageAsync(uploadRequest);
            }

            curriculum.Title = string.IsNullOrWhiteSpace(request.Title) ? curriculum.Title : request.Title;
            curriculum.Description = string.IsNullOrWhiteSpace(request.Description) ? curriculum.Description : request.Description;
            curriculum.Code = string.IsNullOrWhiteSpace(request.Code) ? curriculum.Code : request.Code;

            if (request.Status.HasValue)
                curriculum.Status = (Domain.Enums.CurriculumStatus)(int)request.Status;

            //curriculum.LastModifiedDate = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
            curriculum.LastModifiedDate = DateTimeOffset.UtcNow;

            if (request.KitIds != null && request.KitIds.Any())
            {
                var kitsToRemove = curriculum
                    .CurriculumKits.Where(cs => !request.KitIds.Contains(cs.KitId))
                    .ToList();

                foreach (var kit in kitsToRemove)
                    curriculum.CurriculumKits.Remove(kit);

                foreach (var kitId in request.KitIds)
                {
                    if (!curriculum.CurriculumKits.Any(cs => cs.KitId == kitId))
                        curriculum.CurriculumKits.Add(
                            new Domain.Entities.CurriculumKit { KitId = kitId }
                        );
                }
            }

            await _unitOfWork.Curriculums.UpdateAsync(curriculum, cancellationToken);
        }

        //private async Task UpdateLessonStatusesAsync(
        //    int curriculumId,
        //    Domain.Enums.CurriculumStatus currentCurriculumStatus,
        //    CurriculumStatus newCurriculumStatus,
        //    CancellationToken cancellationToken)
        //{
        //    Expression<Func<Domain.Entities.Lesson, bool>> predicate = null;
        //    Domain.Enums.LessonStatus newLessonStatus;

        //    if (newCurriculumStatus == CurriculumStatus.Pending)
        //    {
        //        predicate = l => l.CurriculumId == curriculumId && l.Status == Domain.Enums.LessonStatus.Draft;
        //        newLessonStatus = Domain.Enums.LessonStatus.Pending;
        //    }
        //    else if (newCurriculumStatus == CurriculumStatus.Published)
        //    {
        //        predicate = l => l.CurriculumId == curriculumId
        //        && (l.Status == Domain.Enums.LessonStatus.Pending || l.Status == Domain.Enums.LessonStatus.Draft);
        //        newLessonStatus = Domain.Enums.LessonStatus.Published;
        //    }
        //    else
        //    {
        //        return; // no need to update lessons
        //    }

        //    var lessons = await _unitOfWork.Lessons.FindAsync(predicate, cancellationToken);

        //    foreach (var lesson in lessons)
        //    {
        //        lesson.Status = newLessonStatus;
        //        lesson.LastModifiedDate = DateTimeOffset.UtcNow;
        //        await _unitOfWork.Lessons.UpdateAsync(lesson, cancellationToken);
        //    }
        //}

        private CurriculumResponse MapToResponse(Domain.Entities.Curriculum curriculum)
        {
            var response = new CurriculumResponse
            {
                Id = curriculum.Id,
                Code = curriculum.Code,
                Title = curriculum.Title,
                ImageUrl = curriculum.ImageUrl,
                Description = curriculum.Description,
                Status = (CurriculumStatus)curriculum.Status,
                CreatedByUserId = curriculum.CreatedByUserId.ToString(),
                CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(curriculum.CreatedDate),
                LastModifiedDate = curriculum.LastModifiedDate.HasValue
                    ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(curriculum.LastModifiedDate.Value)
                    : null,
                ApprovedByUserId = curriculum.ApprovedByUserId?.ToString(),
                ApprovedAt = curriculum.ApprovedAt.HasValue
                    ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(curriculum.ApprovedAt.Value)
                    : null,
            };

            return response;
        }
    }
}
