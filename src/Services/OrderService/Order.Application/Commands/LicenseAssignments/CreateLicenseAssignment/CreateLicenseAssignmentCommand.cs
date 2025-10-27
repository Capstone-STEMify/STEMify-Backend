using FluentValidation;
using MediatR;
using Order.Domain.Enums;

namespace Order.Application.Commands.LicenseAssignments.CreateLicenseAssignment
{
    public class CreateLicenseAssignmentCommand : IRequest<Shared.Protos.Order.GrpcLicenseAssignmentModel>
    {
        public int SubscriptionOrderId { get; set; }
        public string UserId { get; set; }
        public LicenseType LicenseType { get; set; } // Student, Teacher, OrganizationAdmin
    }

    public class CreateLicenseAssignmentCommandValidator : AbstractValidator<CreateLicenseAssignmentCommand>
    {
        public CreateLicenseAssignmentCommandValidator()
        {
            RuleFor(x => x.SubscriptionOrderId)
                .GreaterThan(0)
                .WithMessage("SubscriptionOrderId must be greater than 0.");

            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("UserId is required.");

            RuleFor(x => x.LicenseType)
                .IsInEnum()
                .WithMessage("LicenseType must be a valid enum value.");
        }
    }
}