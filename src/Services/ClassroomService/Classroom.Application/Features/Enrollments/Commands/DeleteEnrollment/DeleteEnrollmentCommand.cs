using MediatR;

namespace Classroom.Application.Features.Enrollments.Commands.DeleteEnrollment
{
    public class DeleteEnrollmentCommand : IRequest<bool>
    {
        public int EnrollmentId { get; set; }

        public DeleteEnrollmentCommand(int enrollmentId)
        {
            EnrollmentId = enrollmentId;
        }
    }
}
