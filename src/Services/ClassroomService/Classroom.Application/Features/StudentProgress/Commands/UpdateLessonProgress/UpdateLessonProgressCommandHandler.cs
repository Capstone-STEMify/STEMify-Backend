using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Features.CourseEnrollments.Commands.UpdateCourseEnrollment;
using Classroom.Application.Models.ProgressModels;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateLessonProgress
{
    public class UpdateLessonProgressCommandHandler
        : IRequestHandler<UpdateLessonProgressCommand, StudentLessonProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IGrpcLessonClient _grpcLessonClient;
        private readonly IGrpcCourseClient _grpcCourseClient;
        private readonly IMediator _mediator;

        public UpdateLessonProgressCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcLessonClient grpcLessonClient,
            IGrpcCourseClient grpcCourseClient,
            IMediator mediator
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _grpcLessonClient =
                grpcLessonClient ?? throw new ArgumentNullException(nameof(grpcLessonClient));
            _grpcCourseClient =
                grpcCourseClient ?? throw new ArgumentNullException(nameof(grpcCourseClient));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<StudentLessonProgressModel> Handle(
            UpdateLessonProgressCommand request,
            CancellationToken cancellationToken
        )
        {
            var lessonProgress = await _unitOfWork.LessonProgress.FindByIdAsync(
                request.LessonProgressId,
                cancellationToken
            );
            if (lessonProgress == null)
            {
                throw new InvalidOperationException(
                    "Lesson progress not found."
                );
            }
            lessonProgress.Status = request.Status;
            if(request.Status == ProgressStatus.Completed)
            {
                lessonProgress.CompletedAt = DateTime.UtcNow;
            }

            await _unitOfWork.LessonProgress.UpdateAsync(lessonProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if(lessonProgress.Status == ProgressStatus.Completed) 
            {
                await UpdateCourseEnrollment(lessonProgress.EnrollmentId, cancellationToken);
            }
            
            return new StudentLessonProgressModel
            {
                Id = lessonProgress.Id,
                LessonId = lessonProgress.LessonId,
                Status = lessonProgress.Status.ToString(),
            };
        }

        // Update the overall course enrollment progress based on lesson progress

        private async Task UpdateCourseEnrollment(int enrollmentId, CancellationToken cancellationToken)
        {
            var allLessonProgress = await _unitOfWork.LessonProgress.FindAsync(
                                            lp => lp.EnrollmentId == enrollmentId,
                                            cancellationToken
                                        );
            if (allLessonProgress != null && allLessonProgress.Count > 0)
            {
                var progressPercentage = allLessonProgress.Count(lp => lp.Status == ProgressStatus.Completed) * 100 /
                                     allLessonProgress.Count;
                var updateEnrollmentCommand = new UpdateCourseEnrollmentCommand
                {
                    Id = enrollmentId,
                    ProgressPercentage = progressPercentage,
                    Status = progressPercentage == 100 ? EnrollmentStatus.Completed : null
                };
                await _mediator.Send(updateEnrollmentCommand, cancellationToken);
            }
        }
    }
}
