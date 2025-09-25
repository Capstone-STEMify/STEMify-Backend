using MediatR;
using Resource.Application.Commands.Section;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Lessons;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Section
{
    public class UpdateSectionCommandHandler
        : IRequestHandler<UpdateSectionCommand, SectionResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateSectionCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SectionResponse> Handle(
            UpdateSectionCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var section = await _unitOfWork.Sections.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (section == null)
                    return null;

                if (request.Description != null)
                    section.Description = request.Description;
                if (request.Title != null)
                    section.Title = request.Title;
                if (request.Duration.HasValue)
                    section.Duration = request.Duration.Value;
                if (request.IsVisibleToStudent.HasValue)
                    section.IsVisibleToStudent = request.IsVisibleToStudent.Value;

                section.Status = (Domain.Enums.SectionStatus)(int)request.Status;

                await _unitOfWork.Sections.UpdateAsync(section, cancellationToken);
                // Update the lesson's total duration after updating the section
                var spec = new LessonByIdSpecification(section.LessonId);
                var lesson = await _unitOfWork.Lessons.FirstOrDefaultAsync(spec, cancellationToken);
                if (lesson != null)
                {
                    lesson.Duration = lesson.Sections?.Sum(s => s.Duration) ?? 0;
                    await _unitOfWork.Lessons.UpdateAsync(lesson);
                }
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new SectionResponse
                {
                    Id = section.Id,
                    Title = section.Title,
                    Description = section.Description,
                    Duration = section.Duration,
                    Status = (SectionStatus)section.Status,
                    OrderIndex = section.OrderIndex,
                    LessonId = section.LessonId,
                    IsVisibleToStudent = section.IsVisibleToStudent
                };
                response.QuizIds.AddRange(
                    section.Quizzes?.Select(x => x.Id) ?? Enumerable.Empty<int>()
                );
                response.ContentIds.AddRange(
                    section.Contents?.Select(x => x.Id) ?? Enumerable.Empty<int>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the section: {ex.Message}",
                    ex
                );
            }
        }
    }
}
