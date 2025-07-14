using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Models.ProgressModels;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateLessonProgress
{
    public class UpdateLessonProgressCommandHandler
        : IRequestHandler<UpdateLessonProgressCommand, StudentLessonProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IGrpcLessonClient _grpcLessonClient;

        public UpdateLessonProgressCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcLessonClient grpcLessonClient
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _grpcLessonClient =
                grpcLessonClient ?? throw new ArgumentNullException(nameof(grpcLessonClient));
        }

        public async Task<StudentLessonProgressModel> Handle(
            UpdateLessonProgressCommand request,
            CancellationToken cancellationToken
        )
        {
            var lessonProgress = await _unitOfWork.LessonProgress.FindOneAsync(
                sp => sp.EnrollmentId == request.EnrollmentId && sp.LessonId == request.LessonId,
                cancellationToken
            );
            if (lessonProgress == null)
            {
                throw new InvalidOperationException(
                    "Lesson progress not found for the specified enrollment and lesson."
                );
            }
            lessonProgress.Status = ProgressStatus.InProgress;

            // get section IDs for the lesson from the gRPC service
            var sectionIds = (
                await _grpcLessonClient.GetLessonByIdAsync(request.LessonId)
            ).SectionIds;

            // Add section progress for each section in the lesson
            foreach (var sectionId in sectionIds)
            {
                var sectionProgress = new StudentSectionProgress
                {
                    StudentLessonProgressId = lessonProgress.Id,
                    SectionId = sectionId,
                    Status = ProgressStatus.InProgress, // Default status for new sections
                };
                await _unitOfWork.SectionProgress.AddAsync(sectionProgress, cancellationToken);
            }

            await _unitOfWork.LessonProgress.UpdateAsync(lessonProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new StudentLessonProgressModel
            {
                Id = lessonProgress.Id,
                LessonId = lessonProgress.LessonId,
                Status = lessonProgress.Status.ToString(),
            };
        }
    }
}
