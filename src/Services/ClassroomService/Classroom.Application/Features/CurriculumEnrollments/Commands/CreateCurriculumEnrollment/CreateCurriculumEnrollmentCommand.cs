using Classroom.Application.Models.EnrollmentModels;
using MediatR;

namespace Classroom.Application.Features.CurriculumEnrollments.Commands.CreateCurriculumEnrollment
{
    public class CreateCurriculumEnrollmentCommand : IRequest<CurriculumEnrollmentModel>
    {
        public Guid StudentId { get; set; }
        public int CurriculumId { get; set; }
    }
}
