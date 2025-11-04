using MediatR;

namespace Classroom.Application.Features.StudentAssignment.Commands.CreateStudentAssignment
{
    public class CreateStudentAssignmentCommand : IRequest
    {
        public int AssignmentId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int StudentSectionProgressId { get; set; }
        public DateTime? DueDate { get; set; }
        public int? MaxAttemptAllowed { get; set; }
    }
}
