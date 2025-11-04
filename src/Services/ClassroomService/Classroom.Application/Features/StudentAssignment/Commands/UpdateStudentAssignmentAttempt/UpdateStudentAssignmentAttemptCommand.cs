using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.StudentAssignment.Commands.UpdateStudentAssignmentAttempt
{
    public class UpdateStudentAssignmentAttemptCommand : IRequest<GrpcAssignmentAttemptResponse>
    {
        public int Id { get; set; }
        public List<QuestionGradeCommand> Grades { get; set; } = new();
    }

    public class QuestionGradeCommand
    {
        public int AssignmentQuestionAttemptId { get; set; }
        public List<RubricScoreCommand> RubricScores { get; set; } = new();
    }

    public class RubricScoreCommand
    {
        public int RubricCriterionId { get; set; }
        public decimal Points { get; set; }
    }
}