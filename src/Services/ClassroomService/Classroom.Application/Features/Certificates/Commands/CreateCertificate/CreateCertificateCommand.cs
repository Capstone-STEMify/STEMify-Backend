using FluentValidation;
using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Certificates.Commands.CreateCertificate
{
    public class CreateCertificateCommand : IRequest<GrpcCertificateResponse>
    {
        public Guid UserId { get; set; }
        public int? CourseEnrollmentId { get; set; }
        public int? CurriculumEnrollmentId { get; set; }
        public CertificateType CertificateType { get; set; }
    }

    public class CreateCertificateCommandValidator : AbstractValidator<CreateCertificateCommand>
    {
        public CreateCertificateCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("UserId is required.");

            RuleFor(x => x)
                .Must(cmd => cmd.CertificateType switch
                {
                    CertificateType.Course => cmd.CourseEnrollmentId.HasValue && !cmd.CurriculumEnrollmentId.HasValue,
                    CertificateType.Curriculum => cmd.CurriculumEnrollmentId.HasValue && !cmd.CourseEnrollmentId.HasValue,
                    _ => false
                })
                .WithMessage("Invalid Enrollment/Curriculum assignment based on CertificateType.");
        }
    }
}
