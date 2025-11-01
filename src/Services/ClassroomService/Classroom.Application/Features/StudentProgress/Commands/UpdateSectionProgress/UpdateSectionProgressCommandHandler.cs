using Classroom.Application.Common.Interfaces;
using Classroom.Application.Features.StudentProgress.Commands.UpdateLessonProgress;
using Classroom.Application.Models.ProgressModels;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateSectionProgress
{
    public class UpdateSectionProgressCommandHandler
        : IRequestHandler<UpdateSectionProgressCommand, StudentSectionProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public UpdateSectionProgressCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IMediator mediator
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<StudentSectionProgressModel> Handle(
            UpdateSectionProgressCommand request,
            CancellationToken cancellationToken
        )
        {
            StudentSectionProgress? sectionProgress = null;
            if (request.SectionProgressId.HasValue)
            {
                sectionProgress = await _unitOfWork.SectionProgress.FindByIdAsync(
                    request.SectionProgressId.Value,
                    cancellationToken
                );
            }
            else
            {
                sectionProgress = await _unitOfWork.SectionProgress.FindOneAsync(
                sp =>
                    sp.LessonProgress.EnrollmentId == request.EnrollmentId
                    && sp.LessonProgress.LessonId == request.LessonId
                    && sp.SectionId == request.SectionId,
                cancellationToken
            );
            }

            if (sectionProgress == null)
                throw new InvalidOperationException("Section progress not found.");

            sectionProgress.Status = request.Status;
            if (request.Status == ProgressStatus.Completed)
                sectionProgress.CompletedAt = DateTime.UtcNow;


            await _unitOfWork.SectionProgress.UpdateAsync(sectionProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Nếu section hoàn thành, cập nhật lesson progress
            if (request.Status == ProgressStatus.Completed)
            {
                await UpdateLessonProgress(
                    sectionProgress.StudentLessonProgressId,
                    cancellationToken
                );
            }

            return new StudentSectionProgressModel
            {
                Id = sectionProgress.Id,
                SectionId = sectionProgress.SectionId,
                Status = sectionProgress.Status.ToString(),
                CompletedAt = sectionProgress.CompletedAt
            };
        }


        private async Task UpdateLessonProgress(
            int lessonProgressId,
            CancellationToken cancellationToken
        )
        {
            var notCompletedSection = await _unitOfWork.SectionProgress.AnyAsync(
                sp =>
                    sp.StudentLessonProgressId == lessonProgressId
                    && sp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedSection)
                return;

            // All sections are completed, update lesson progress to completed
            await _mediator.Send(
                new UpdateLessonProgressCommand
                {
                    LessonProgressId = lessonProgressId,
                    Status = ProgressStatus.Completed
                },
                cancellationToken
            );
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}