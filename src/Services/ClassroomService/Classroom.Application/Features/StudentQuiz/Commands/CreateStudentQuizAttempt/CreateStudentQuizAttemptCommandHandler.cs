using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Extensions.Mapping;
using Classroom.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Classroom;
using Shared.Protos.Resource;

namespace Classroom.Application.Features.StudentQuiz.Commands.CreateStudentQuizAttempt
{
    public class CreateStudentQuizAttemptCommandHandler : IRequestHandler<CreateStudentQuizAttemptCommand, GrpcQuizAttemptResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IGrpcQuizClient _quizClient;
        private readonly ILogger<CreateStudentQuizAttemptCommandHandler> _logger;

        public CreateStudentQuizAttemptCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcQuizClient quizClient,
            ILogger<CreateStudentQuizAttemptCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _quizClient = quizClient;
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

            // Get the Quiz entity to retrieve CooldownHours
            var quiz = await _quizClient.GetQuizByIdAsync(studentQuiz.QuizId);
            if (quiz == null)
            {
                _logger.LogWarning("Quiz with Id: {Id} not found", studentQuiz.QuizId);
                throw new KeyNotFoundException($"Quiz with Id {studentQuiz.QuizId} not found.");
            }

            var now = DateTime.UtcNow;

            // Check attempt limitations with cooldown logic
            if (studentQuiz.MaxAttemptAllowed.HasValue)
            {
                if (studentQuiz.AttemptCount < studentQuiz.MaxAttemptAllowed.Value)
                {
                    // Still have attempts available
                    await CreateQuizAttempt(studentQuiz, quiz, cancellationToken);
                }
                else if (studentQuiz.NextAttemptAvailableAt.HasValue && now >= studentQuiz.NextAttemptAvailableAt.Value)
                {
                    // Cooldown finished, allow new attempt
                    await CreateQuizAttempt(studentQuiz, quiz, cancellationToken);
                }
                else
                {
                    // Cooldown not finished or no cooldown set
                    if (studentQuiz.NextAttemptAvailableAt.HasValue)
                    {
                        var timeRemaining = studentQuiz.NextAttemptAvailableAt.Value - now;
                        _logger.LogWarning("Cooldown period active for StudentQuizId: {StudentQuizId}. Time remaining: {TimeRemaining}",
                            request.StudentQuizId, timeRemaining);
                        throw new InvalidOperationException(
                            $"You must wait {timeRemaining.Hours} hours and {timeRemaining.Minutes} minutes before attempting this quiz again.");
                    }
                    else
                    {
                        _logger.LogWarning("Maximum attempts reached for StudentQuizId: {StudentQuizId}", request.StudentQuizId);
                        throw new InvalidOperationException("Maximum attempts reached for this quiz.");
                    }
                }
            }
            else
            {
                // No attempt limit, create attempt
                await CreateQuizAttempt(studentQuiz, quiz, cancellationToken);
            }

            var quizAttempts = await _unitOfWork.QuizAttempts
                .FindAsync(q => q.StudentQuizId == request.StudentQuizId, cancellationToken);

            var lastAttempt = quizAttempts.OrderByDescending(q => q.AttemptNumber).FirstOrDefault();

            return lastAttempt?.ToGrpcQuizAttemptResponse()
                ?? throw new InvalidOperationException("Failed to create quiz attempt.");
        }

        private async Task CreateQuizAttempt(Domain.Entities.StudentQuiz studentQuiz, QuizResponse quiz, CancellationToken cancellationToken)
        {
            var quizAttempts = await _unitOfWork.QuizAttempts
                .FindAsync(q => q.StudentQuizId == studentQuiz.Id, cancellationToken);

            var quizAttempt = new QuizAttempt
            {
                StudentQuizId = studentQuiz.Id,
                StartedAt = DateTime.UtcNow,
                Status = Domain.Enums.QuizAttemptStatus.InProgress,
                AttemptNumber = quizAttempts.Count + 1,
                TotalScore = 0
            };
            await _unitOfWork.QuizAttempts.AddAsync(quizAttempt, cancellationToken);

            // Update StudentQuiz attempt count and status  
            studentQuiz.AttemptCount += 1;
            studentQuiz.Status = Domain.Enums.StudentQuizStatus.InProgress;

            // Set cooldown if reaching max attempts and cooldown is configured
            if (studentQuiz.MaxAttemptAllowed.HasValue &&
                studentQuiz.AttemptCount >= studentQuiz.MaxAttemptAllowed.Value &&
                quiz.CooldownHours.HasValue)
            {
                studentQuiz.NextAttemptAvailableAt = DateTime.UtcNow.AddHours(quiz.CooldownHours.Value);
                _logger.LogInformation("Cooldown set for StudentQuizId: {StudentQuizId} until {NextAttemptAvailableAt}",
                    studentQuiz.Id, studentQuiz.NextAttemptAvailableAt);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created new quiz attempt for StudentQuizId: {StudentQuizId}, AttemptNumber: {AttemptNumber}",
                studentQuiz.Id, quizAttempt.AttemptNumber);
        }
    }
}