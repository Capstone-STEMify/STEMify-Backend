using Classroom.Application.Models.EnrollmentModels;
using MediatR;

namespace Classroom.Application.Features.CourseEnrollments.Commands.CreateCourseEnrollment
{
    public class CreateCourseEnrollmentCommand : IRequest<CourseEnrollmentModel>
    {
        public Guid StudentId { get; set; }
        public int CourseId { get; set; }
    }
}
