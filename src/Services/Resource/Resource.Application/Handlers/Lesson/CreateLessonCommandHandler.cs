using MediatR;
using Resource.Application.Commands.Lesson;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Lesson
{
    public class CreateLessonCommandHandler : IRequestHandler<CreateLessonCommand, LessonResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateLessonCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LessonResponse> Handle(
            CreateLessonCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var lesson = new Domain.Entities.Lesson
                {
                    Title = request.Title,
                    ImageUrl = request.ImageUrl,
                    Description = request.Description,
                    OrderIndex = request.OrderIndex,
                    Duration = request.Duration,
                    Status = (Domain.Enums.LessonStatus)(int)request.Status,
                    CreatedByUserId = request.CreatedByUserId,
                    CourseId = request.CourseId,
                };

                await _unitOfWork.Lessons.AddAsync(lesson, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new LessonResponse
                {
                    Id = lesson.Id,
                    Description = lesson.Description,
                    Duration = lesson.Duration,
                    Status = (LessonStatus)lesson.Status,
                    OrderIndex = lesson.OrderIndex,
                    Title = lesson.Title,
                    ImageUrl = lesson.ImageUrl,
                    CreatedByUserId = lesson.CreatedByUserId.ToString(),
                    CourseId = lesson.CourseId,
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

                response.CategoryNames.AddRange(
                   lesson.Course?
                       .CourseCategories?.Where(cc =>
                           cc.Category != null && !string.IsNullOrEmpty(cc.Category.CategoryName)
                       )
                       .Select(cc => cc.Category.CategoryName) ?? Enumerable.Empty<string>()
               );

                response.SkillNames.AddRange(
                    lesson.Course?
                        .CourseSkills?.Where(cc =>
                            cc.Skill != null && !string.IsNullOrEmpty(cc.Skill.SkillName)
                        )
                        .Select(cc => cc.Skill.SkillName) ?? Enumerable.Empty<string>()
                );

                response.StandardNames.AddRange(
                    lesson.Course?
                        .CourseStandards?.Where(cc =>
                            cc.Standard != null && !string.IsNullOrEmpty(cc.Standard.StandardName)
                        )
                        .Select(cc => cc.Standard.StandardName) ?? Enumerable.Empty<string>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the lesson: {ex.Message}",
                    ex
                );
            }
        }
    }
}
