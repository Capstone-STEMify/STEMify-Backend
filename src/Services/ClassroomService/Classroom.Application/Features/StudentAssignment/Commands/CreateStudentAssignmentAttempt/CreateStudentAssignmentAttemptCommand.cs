using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.StudentAssignment.Commands.CreateStudentAssignmentAttempt
{
    public class CreateStudentAssignmentAttemptCommand : IRequest<GrpcAssignmentAttemptResponse>
    {
        public int StudentAssignmentId { get; set; }
        public List<AssignmentQuestionAttemptCommand> AssignmentQuestionAttempts { get; set; } = [];
    }

    public class AssignmentQuestionAttemptCommand
    {
        public int AssignmentQuestionId { get; set; }
        public string? AnswerText { get; set; }
        public string? AnswerFileUrl { get; set; }
    }
}
