using MediatR;
using Resource.Application.Commands.Lesson;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Lesson
{
    public class UpdateLessonCommandHandler : IRequestHandler<UpdateLessonCommand, LessonResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateLessonCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LessonResponse> Handle(
            UpdateLessonCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var lesson = await _unitOfWork.Lessons.FindByIdAsync(request.Id, cancellationToken);
                if (lesson == null)
                    return null;

                lesson.Description = request.Description;
                lesson.Duration = request.Duration;
                lesson.Status = (Domain.Enums.LessonStatus)(int)request.Status;
                lesson.Title = request.Title;
                lesson.ImageUrl = request.ImageUrl;
                lesson.OrderIndex = request.OrderIndex;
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
