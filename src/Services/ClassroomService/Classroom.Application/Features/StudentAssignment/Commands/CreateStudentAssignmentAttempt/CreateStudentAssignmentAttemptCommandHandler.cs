using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Specifications.StudentAssignment;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.StudentAssignment.Commands.CreateStudentAssignmentAttempt
{
    public class CreateStudentAssignmentAttemptCommandHandler : IRequestHandler<CreateStudentAssignmentAttemptCommand, GrpcAssignmentAttemptResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<CreateStudentAssignmentAttemptCommandHandler> _logger;

        public CreateStudentAssignmentAttemptCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<CreateStudentAssignmentAttemptCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<GrpcAssignmentAttemptResponse> Handle(CreateStudentAssignmentAttemptCommand request, CancellationToken cancellationToken)
        {
            var spec = new GetStudentAssignmentByIdSpecification(request.StudentAssignmentId);
            var studentAssignment = await _unitOfWork.StudentAssignments.FirstOrDefaultAsync(spec, cancellationToken);
            if (studentAssignment == null)
            {
                _logger.LogWarning("StudentAssignment with Id: {Id} not found", request.StudentAssignmentId);
                throw new KeyNotFoundException($"StudentAssignment with Id {request.StudentAssignmentId} not found.");
            }
            if (studentAssignment.MaxAttemptAllowed.HasValue &&
                studentAssignment.AttemptCount >= studentAssignment.MaxAttemptAllowed.Value)
            {
                _logger.LogWarning("Maximum attempts reached for StudentAssignmentId: {StudentAssignmentId}", request.StudentAssignmentId);
                throw new InvalidOperationException("Maximum attempts reached for this assignment.");
            }

            if (studentAssignment.DueDate.HasValue && studentAssignment.DueDate.Value < DateTime.UtcNow)
            {
                studentAssignment.Status = StudentAssignmentStatus.Expired;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                throw new InvalidOperationException("Assignment has expired.");
            }

            var assignmentAttempt = new AssignmentAttempt
            {
                StudentAssignmentId = request.StudentAssignmentId,
                Status = Domain.Enums.AssignmentAttemptStatus.UnderReview,
                AttemptNumber = studentAssignment.AttemptCount + 1,
                TotalScore = 0,
                TeacherId = studentAssignment.StudentSectionProgress.LessonProgress.CourseEnrollment.CurriculumEnrollment.Classroom.TeacherId.ToString() ?? "",
                AssignmentQuestionAttempts = request.AssignmentQuestionAttempts.Select(q => new AssignmentQuestionAttempt
                {
                    AssignmentQuestionId = q.AssignmentQuestionId,
                    AnswerText = q.AnswerText,
                    AnswerFileUrl = q.AnswerFileUrl,
                    Points = 0
                }).ToList()
            };
            await _unitOfWork.AssignmentAttempts.AddAsync(assignmentAttempt, cancellationToken);

            studentAssignment.AttemptCount++;
            studentAssignment.Status = Domain.Enums.StudentAssignmentStatus.Submitted;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created new assignment attempt for StudentAssignmentId: {StudentAssignmentId}, AttemptNumber: {AttemptNumber}",
                request.StudentAssignmentId, assignmentAttempt.AttemptNumber);
            return assignmentAttempt.ToGrpcAssignmentAttemptResponse();
        }
    }
}
