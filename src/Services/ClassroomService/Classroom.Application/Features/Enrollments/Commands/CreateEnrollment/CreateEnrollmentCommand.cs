using Classroom.Application.Models.EnrollmentModels;
using MediatR;

namespace Classroom.Application.Features.Enrollments.Commands.CreateEnrollment
{
    public class CreateEnrollmentCommand : IRequest<EnrollmentModel>
    {
        public Guid StudentId { get; set; }
        public int ClassroomId { get; set; }
    }
}
