using Classroom.Application.Common.Interfaces;
using Classroom.Application.Features.StudentProgress.Commands.UpdateSectionProgress;
using Classroom.Application.Models.ProgressModels;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateSectionProgress
{
    public class UpdateSectionProgressCommandHandler : IRequestHandler<UpdateSectionProgressCommand, StudentSectionProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        public UpdateSectionProgressCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<StudentSectionProgressModel> Handle(UpdateSectionProgressCommand request, CancellationToken cancellationToken)
        {
            var sectionProgress = await _unitOfWork.SectionProgress.FindOneAsync(
                sp => sp.StudentLessonProgressId == request.LessonProgressId && sp.SectionId == request.SectionId,
                cancellationToken
            );
            if (sectionProgress == null)
            {
                throw new InvalidOperationException("Section progress not found.");
            }

            sectionProgress.Status = ProgressStatus.Completed;
            sectionProgress.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.SectionProgress.UpdateAsync(sectionProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // If the section is completed, check if lesson and course are completed
            await UpdateLessonAndCourseProgress(request.LessonProgressId, cancellationToken);

            return new StudentSectionProgressModel
            {
                Id = sectionProgress.Id,
                SectionId = sectionProgress.SectionId,
                Status = sectionProgress.Status.ToString(),
            };
        }

        private async Task UpdateLessonAndCourseProgress(int lessonProgressId, CancellationToken cancellationToken)
        {
            // If the section is completed, check if all sections in the lesson are completed
            var notCompletedSection = await _unitOfWork.SectionProgress.AnyAsync(
                sp => sp.StudentLessonProgressId == lessonProgressId && sp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedSection)
                return;

            // If all sections are completed, update the lesson progress status
            var lessonProgress = await _unitOfWork.LessonProgress.FindByIdAsync(lessonProgressId, cancellationToken);

            if (lessonProgress == null)
                return;

            lessonProgress.Status = ProgressStatus.Completed;
            lessonProgress.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.LessonProgress.UpdateAsync(lessonProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Update the enrollment status to Completed if all lessons are completed
            var notCompletedLesson = await _unitOfWork.LessonProgress.AnyAsync(
                lp => lp.EnrollmentId == lessonProgress.EnrollmentId && lp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedLesson)
                return;

            // If all lessons are completed, update the enrollment progress status
            var enrollment = await _unitOfWork.Enrollments.FindByIdAsync(lessonProgress.EnrollmentId, cancellationToken);
            if (enrollment != null)
            {
                enrollment.Status = EnrollmentStatus.Completed;
                enrollment.CompletedAt = DateTime.UtcNow;

                await _unitOfWork.Enrollments.UpdateAsync(enrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
