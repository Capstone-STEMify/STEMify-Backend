
using Classroom.Domain.Entities;
using Shared.Protos.Classroom;

namespace Classroom.Application.Extensions.Mapping
{
    public static class StudentQuizMappingExtension
    {
        public static GrpcQuizAttemptResponse ToGrpcQuizAttemptResponse(this QuizAttempt quizAttempt)
        {
            if (quizAttempt == null)
                throw new ArgumentNullException(nameof(quizAttempt));
            return new GrpcQuizAttemptResponse
            {
                Id = quizAttempt.Id,
                StudentQuizId = quizAttempt.StudentQuizId,
                StartedAt = quizAttempt.StartedAt.ToString("o"),
                CompletedAt = quizAttempt.CompletedAt?.ToString("o"),
                Status = quizAttempt.Status.ToString(),
                AttemptNumber = quizAttempt.AttemptNumber,
                TotalScore = (long?)quizAttempt.TotalScore
            };
        }

        public static GrpcStudentQuizResponse ToGprcStudentQuizResponse(this StudentQuiz studentQuiz)
        {
            if (studentQuiz == null)
                throw new ArgumentNullException(nameof(studentQuiz));
            var response = new GrpcStudentQuizResponse
            {
                Id = studentQuiz.Id,
                StudentId = studentQuiz.StudentId,
                QuizId = studentQuiz.QuizId,
                AssignedAt = studentQuiz.AssignedAt.ToString("o"),
                DueDate = studentQuiz.DueDate?.ToString("o"),
                Status = studentQuiz.Status.ToString(),
                AttemptCount = studentQuiz.AttemptCount,
                MaxAttemptAllowed = studentQuiz.MaxAttemptAllowed,
                FinalScore = (long?)studentQuiz.FinalScore,
            };
            response.Attempts.AddRange(studentQuiz.QuizAttempts
                .Select(qa => qa.ToGrpcQuizAttemptResponse()));
            return response;
        }
    }
}
