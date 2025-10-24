using Classroom.Application.Common.Interfaces;
using Classroom.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateSectionProgress
{
    public class CreateSectionProgressCommandHandler : IRequestHandler<CreateSectionProgressCommand, Unit>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<CreateSectionProgressCommandHandler> _logger;
        public CreateSectionProgressCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<CreateSectionProgressCommandHandler> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Unit> Handle(CreateSectionProgressCommand request, CancellationToken cancellationToken)
        {
            var sectionProgress = new StudentSectionProgress
            {
                StudentLessonProgressId = request.StudentLessonProgressId,
                SectionId = request.SectionId,
                Status = request.Status,
            };
            await _unitOfWork.SectionProgress.AddAsync(sectionProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created section progress for SectionId: {SectionId}, StudentLessonProgressId: {StudentLessonProgressId}", request.SectionId, request.StudentLessonProgressId);
            return Unit.Value;
        }
    }
}
