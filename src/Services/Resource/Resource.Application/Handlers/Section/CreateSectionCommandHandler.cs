using MediatR;
using Resource.Application.Commands.Section;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Lessons;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Section
{
    public class CreateSectionCommandHandler
        : IRequestHandler<CreateSectionCommand, SectionResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateSectionCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SectionResponse> Handle(
            CreateSectionCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new LessonByIdSpecification(request.LessonId);
                var lesson = await _unitOfWork.Lessons.FirstOrDefaultAsync(spec, cancellationToken);
                if (lesson == null)
                {
                    throw new KeyNotFoundException(
                        $"Lesson with ID {request.LessonId} does not exist."
                    );
                }

                var section = new Domain.Entities.Section
                {
                    Title = request.Title,
                    Description = request.Description,
                    Duration = request.Duration,
                    Status = (Domain.Enums.SectionStatus)(int)request.Status,
                    LessonId = request.LessonId,
                    OrderIndex = lesson.Sections.Count,
                    IsVisibleToStudent = request.IsVisibleToStudent,
                };

                await _unitOfWork.Sections.AddAsync(section, cancellationToken);
                // Update the lesson's total duration after adding the section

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
                    IsVisibleToStudent = section.IsVisibleToStudent,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the section: {ex.Message}",
                    ex
                );
            }
        }
    }
}
