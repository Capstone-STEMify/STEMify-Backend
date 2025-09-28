using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Features.StudentProgress.Commands.UpdateSectionProgress;
using Classroom.Application.Models.ProgressModels;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateSectionProgress
{
    public class UpdateSectionProgressCommandHandler
        : IRequestHandler<UpdateSectionProgressCommand, StudentSectionProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IGrpcLessonClient _grpcLessonClient;
        private readonly IGrpcCourseClient _grpcCourseClient;
        private readonly IUserCacheService _userCache;

        public UpdateSectionProgressCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IPublishEndpoint publishEndpoint,
            IGrpcLessonClient grpcLessonClient,
            IGrpcCourseClient grpcCourseClient,
            IUserCacheService userCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _publishEndpoint =
                publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));
            _grpcLessonClient =
                grpcLessonClient ?? throw new ArgumentNullException(nameof(grpcLessonClient));
            _grpcCourseClient =
                grpcCourseClient ?? throw new ArgumentNullException(nameof(grpcCourseClient));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
        }

        public async Task<StudentSectionProgressModel> Handle(
            UpdateSectionProgressCommand request,
            CancellationToken cancellationToken
        )
        {
            var sectionProgress = await _unitOfWork.SectionProgress.FindOneAsync(
                sp =>
                    sp.LessonProgress.EnrollmentId == request.EnrollmentId
                    && sp.LessonProgress.LessonId == request.LessonId
                    && sp.SectionId == request.SectionId,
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
            await UpdateLessonAndCourseProgress(
                sectionProgress.StudentLessonProgressId,
                cancellationToken
            );

            return new StudentSectionProgressModel
            {
                Id = sectionProgress.Id,
                SectionId = sectionProgress.SectionId,
                Status = sectionProgress.Status.ToString(),
            };
        }

        private async Task UpdateLessonAndCourseProgress(
            int lessonProgressId,
            CancellationToken cancellationToken
        )
        {
            // If the section is completed, check if all sections in the lesson are completed
            var notCompletedSection = await _unitOfWork.SectionProgress.AnyAsync(
                sp =>
                    sp.StudentLessonProgressId == lessonProgressId
                    && sp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedSection)
                return;

            // If all sections are completed, update the lesson progress status
            var lessonProgress = await _unitOfWork.LessonProgress.FindByIdAsync(
                lessonProgressId,
                cancellationToken
            );

            if (lessonProgress == null || lessonProgress.Status == ProgressStatus.Completed)
                return;

            lessonProgress.Status = ProgressStatus.Completed;
            lessonProgress.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.LessonProgress.UpdateAsync(lessonProgress, cancellationToken);

            var enrollment = await _unitOfWork.CourseEnrollments.FindByIdAsync(
                lessonProgress.EnrollmentId,
                cancellationToken
            );
            if (enrollment == null)
                return;
            var student = await _userCache.GetByIdAsync(enrollment.StudentId, cancellationToken);
            var lesson = await _grpcLessonClient.GetLessonByIdAsync(lessonProgress.LessonId);
            // publish an event to notify that the lesson progress has been updated
            await _publishEndpoint.Publish(
                new LessonCompletedEvent
                {
                    Id = lessonProgress.Id,
                    StudentId = enrollment.StudentId.ToString(),
                    StudentName = student?.Name ?? "Unknown Student",
                    StudentEmail = student?.Email ?? string.Empty,
                    Status = lessonProgress.Status.ToString(),
                    LessonId = lessonProgress.LessonId,
                    LessonName = lesson.Title,
                    CompletedAt = lessonProgress.CompletedAt ?? DateTime.UtcNow,
                },
                cancellationToken
            );

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Update the enrollment status to Completed if all lessons are completed
            var notCompletedLesson = await _unitOfWork.LessonProgress.AnyAsync(
                lp =>
                    lp.EnrollmentId == lessonProgress.EnrollmentId
                    && lp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedLesson)
                return;

            // If all lessons are completed, update the enrollment progress status
            enrollment.Status = EnrollmentStatus.Completed;
            enrollment.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.CourseEnrollments.UpdateAsync(enrollment, cancellationToken);
            // Publish an event to notify that the course has been completed
            var course = await _grpcCourseClient.GetCourseByIdAsync(enrollment.CourseId);
            await _publishEndpoint.Publish(
                new CourseCompletedEvent
                {
                    Id = enrollment.Id,
                    StudentId = enrollment.StudentId.ToString(),
                    StudentName = student?.Name ?? "Unknown Student",
                    StudentEmail = student?.Email ?? string.Empty,
                    CourseId = enrollment.CourseId,
                    CourseTitle = course.Title,
                    CompletedAt = enrollment.CompletedAt ?? DateTime.UtcNow,
                },
                cancellationToken
            );

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
