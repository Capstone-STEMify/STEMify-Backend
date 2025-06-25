using MediatR;
using Resource.Application.Commands.Section;
using Resource.Application.Common.Interfaces;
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

                section.Description = request.Description;
                section.Duration = request.Duration;
                section.Status = (Domain.Enums.SectionStatus)(int)request.Status;
                section.OrderIndex = request.OrderIndex;

                await _unitOfWork.Sections.UpdateAsync(section, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new SectionResponse
                {
                    Id = section.Id,
                    Description = section.Description,
                    Duration = section.Duration,
                    Status = (SectionStatus)section.Status,
                    OrderIndex = section.OrderIndex,
                    LessonId = section.LessonId,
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
