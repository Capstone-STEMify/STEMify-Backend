using FluentValidation;
using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Commands.CreatePlanProduct
{
    public class CreatePlanProductCommand : IRequest<GrpcPlanProductResponse>
    {
        public int MinSeats { get; set; }
        public int MaxSeats { get; set; }
        public decimal PricePerSeat { get; set; }
        public Domain.Enums.BillingCycle BillingCycle { get; set; } = Domain.Enums.BillingCycle.Monthly;
        public bool AutoRenew { get; set; } = true;
        public bool HasFreeTrial { get; set; } = false;
        public int? TrialPeriodInDays { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public Domain.Enums.AudienceType AudienceType { get; set; } = Domain.Enums.AudienceType.Individual;
    }

    public class CreatePlanProductCommandValidator : AbstractValidator<CreatePlanProductCommand>
    {
        public CreatePlanProductCommandValidator()
        {
            RuleFor(x => x.MinSeats)
                .GreaterThan(0).WithMessage("MinSeats must be greater than 0.");

            RuleFor(x => x.MaxSeats)
                .GreaterThan(x => x.MinSeats).WithMessage("MaxSeats must be greater than MinSeats.");

            RuleFor(x => x.PricePerSeat)
                .GreaterThanOrEqualTo(0).WithMessage("PricePerSeat cannot be negative.");

            RuleFor(x => x.BillingCycle)
                .IsInEnum().WithMessage("Invalid billing cycle.");

            RuleFor(x => x.AudienceType)
                .IsInEnum().WithMessage("Invalid audience type.");

            When(x => x.HasFreeTrial, () =>
            {
                RuleFor(x => x.TrialPeriodInDays)
                    .NotNull().WithMessage("TrialPeriodInDays is required when HasFreeTrial is true.")
                    .GreaterThan(0).WithMessage("TrialPeriodInDays must be greater than 0.");
            });

            RuleFor(x => x.CreatedByUserId)
            .NotEmpty().WithMessage("CreatedByUserId is required.")
            .Must(BeAValidGuid).WithMessage("CreatedByUserId must be a valid GUID.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(200).WithMessage("Name cannot exceed 200 characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.");
        }

        private bool BeAValidGuid(string guidString)
        {
            return Guid.TryParse(guidString, out _);
        }
    }
}
