using Classroom.Application.Common.Interfaces;
using Classroom.Application.Models.ProgressModels;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateLessonProgress
{
    public class CreateLessonProgressCommandHandler : IRequestHandler<CreateLessonProgressCommand, StudentLessonProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        public CreateLessonProgressCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<StudentLessonProgressModel> Handle(CreateLessonProgressCommand request, CancellationToken cancellationToken)
        {
            var existingProgress = await _unitOfWork.LessonProgress.FindOneAsync(
                sp => sp.EnrollmentId == request.EnrollmentId && sp.LessonId == request.LessonId,
                cancellationToken
            );
            if (existingProgress != null)
            {
                throw new InvalidOperationException("You’ve already started this lesson.");
            }
            var studentLessonProgress = new StudentLessonProgress
            {
                EnrollmentId = request.EnrollmentId,
                LessonId = request.LessonId,
                Status = ProgressStatus.InProgress,
            };
            await _unitOfWork.LessonProgress.AddAsync(studentLessonProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new StudentLessonProgressModel
            {
                Id = studentLessonProgress.Id,
                LessonId = studentLessonProgress.LessonId,
                Status = studentLessonProgress.Status.ToString(),
            };
        }
    }
}
