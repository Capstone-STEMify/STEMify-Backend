using Classroom.Application.Common.Interfaces;
using Classroom.Application.Models.ProgressModels;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateSectionProgress
{
    public class CreateSectionProgressCommandHandler : IRequestHandler<CreateSectionProgressCommand, StudentSectionProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        public CreateSectionProgressCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<StudentSectionProgressModel> Handle(CreateSectionProgressCommand request, CancellationToken cancellationToken)
        {
            var existingProgress = await _unitOfWork.SectionProgress.FindOneAsync(
                sp => sp.StudentLessonProgressId == request.LessonProgressId && sp.SectionId == request.SectionId,
                cancellationToken
            );
            if (existingProgress != null)
            {
                throw new InvalidOperationException("This section has already been completed.");
            }
            var studentSectionProgress = new StudentSectionProgress
            {
                StudentLessonProgressId = request.LessonProgressId,
                SectionId = request.SectionId,
                Status = ProgressStatus.Completed,
            };
            await _unitOfWork.SectionProgress.AddAsync(studentSectionProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new StudentSectionProgressModel
            {
                Id = studentSectionProgress.Id,
                SectionId = studentSectionProgress.SectionId,
                Status = studentSectionProgress.Status.ToString(),
            };
        }
    }
}
