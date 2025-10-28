using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.Common.Interfaces.Grpc;
using Order.Domain.Enums;

namespace Order.Application.Commands.LicenseAssignments.CreateLicenseAssignment
{
    public class CreateLicenseAssignmentCommand : IRequest<Shared.Protos.Order.GrpcLicenseAssignmentListModel>
    {
        public List<CreateLicenseAssignmentModel> LicenseAssignments { get; set; } = new();
    }

    public class CreateLicenseAssignmentModel
    {
        public int OrganizationSubscriptionOrderId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public LicenseType Type { get; set; }
    }

    public class CreateLicenseAssignmentModelValidator : AbstractValidator<CreateLicenseAssignmentModel>
    {
        public CreateLicenseAssignmentModelValidator()
        {
            RuleFor(x => x.OrganizationSubscriptionOrderId)
                .GreaterThan(0)
                .WithMessage("OrganizationSubscriptionOrderId must be greater than 0.");

            RuleFor(x => x.UserEmail)
                .NotEmpty()
                .WithMessage("UserEmail is required.")
                .EmailAddress()
                .WithMessage("UserEmail must be a valid email address.");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Type must be a valid license type (STUDENT, TEACHER, ORGANIZATIONADMIN).");
        }
    }

    public class CreateLicenseAssignmentCommandValidator : AbstractValidator<CreateLicenseAssignmentCommand>
    {
        private readonly IGrpcUserClient _grpcUserClient;
        private readonly ILogger<CreateLicenseAssignmentCommandValidator> _logger;

        public CreateLicenseAssignmentCommandValidator(
            IGrpcUserClient grpcUserClient,
            ILogger<CreateLicenseAssignmentCommandValidator> logger)
        {
            _grpcUserClient = grpcUserClient;
            _logger = logger;

            RuleFor(x => x.LicenseAssignments)
                .NotEmpty()
                .WithMessage("At least one license assignment must be provided.")
                .Must(x => x.Count <= 1000)
                .WithMessage("Cannot process more than 1000 license assignments in a single request.");

            RuleForEach(x => x.LicenseAssignments)
                .SetValidator(new CreateLicenseAssignmentModelValidator())
                .MustAsync(async (model, ct) => await UserExistsAsync(model.UserEmail, ct))
                .WithMessage(x => $"Email does not exist in the system.");

            // NEW: Check for duplicate (same subscription + email + type)
            RuleFor(x => x.LicenseAssignments)
                .Must(CheckNoDuplicatesInRequest)
                .WithMessage("Duplicate license assignment detected: same subscription, email, and type cannot be assigned twice in the same request.");
        }

        private bool CheckNoDuplicatesInRequest(List<CreateLicenseAssignmentModel> assignments)
        {
            var duplicates = assignments
                .GroupBy(a => new
                {
                    a.OrganizationSubscriptionOrderId,
                    Email = a.UserEmail.Trim().ToLowerInvariant(),
                    a.Type
                })
                .Where(g => g.Count() > 1)
                .ToList();

            return duplicates.Count == 0;
        }

        private async Task<bool> UserExistsAsync(string email, CancellationToken ct)
        {
            try
            {
                var response = await _grpcUserClient.CheckUserExists(new List<string> { email });
                return response?.Results?.Any(r =>
                    r.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrEmpty(r.UserId)) ?? false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking user existence for email: {Email}", email);
                return false;
            }
        }
    }
}