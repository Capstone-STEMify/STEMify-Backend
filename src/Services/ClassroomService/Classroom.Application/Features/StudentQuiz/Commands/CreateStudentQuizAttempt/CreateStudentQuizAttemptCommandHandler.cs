using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.StudentQuiz.Commands.CreateStudentQuizAttempt
{
    public class CreateStudentQuizAttemptCommandHandler : IRequestHandler<CreateStudentQuizAttemptCommand, GrpcQuizAttemptResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<CreateStudentQuizAttemptCommandHandler> _logger; 
        public CreateStudentQuizAttemptCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<CreateStudentQuizAttemptCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<GrpcQuizAttemptResponse> Handle(CreateStudentQuizAttemptCommand request, CancellationToken cancellationToken)
        {
            var studentQuiz = await _unitOfWork.StudentQuizzes.FindByIdAsync(request.StudentQuizId, cancellationToken);
            if (studentQuiz == null)
            {
                _logger.LogWarning("StudentQuiz with Id: {Id} not found", request.StudentQuizId);
                throw new KeyNotFoundException($"StudentQuiz with Id {request.StudentQuizId} not found.");
            }
            if (studentQuiz.MaxAttemptAllowed.HasValue &&
                studentQuiz.AttemptCount >= studentQuiz.MaxAttemptAllowed.Value)
            {
                _logger.LogWarning("Maximum attempts reached for StudentQuizId: {StudentQuizId}", request.StudentQuizId);
                throw new InvalidOperationException("Maximum attempts reached for this quiz.");
            }
            var quizAttempts = await _unitOfWork.QuizAttempts
                .FindAsync(q => q.StudentQuizId == request.StudentQuizId, cancellationToken);
            var quizAttempt = new QuizAttempt
            {
                StudentQuizId = request.StudentQuizId,
                StartedAt = DateTime.UtcNow,
                Status = Domain.Enums.QuizAttemptStatus.InProgress,
                AttemptNumber = quizAttempts.Count + 1,
                TotalScore = 0
            };
            await _unitOfWork.QuizAttempts.AddAsync(quizAttempt, cancellationToken);

            // Update StudentQuiz attempt count and status  
            studentQuiz.AttemptCount += 1;
            studentQuiz.Status = Domain.Enums.StudentQuizStatus.InProgress;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created new quiz attempt for StudentQuizId: {StudentQuizId}, AttemptNumber: {AttemptNumber}",
                request.StudentQuizId, quizAttempt.AttemptNumber);
            return quizAttempt.ToGrpcQuizAttemptResponse();
        }
    }
}
