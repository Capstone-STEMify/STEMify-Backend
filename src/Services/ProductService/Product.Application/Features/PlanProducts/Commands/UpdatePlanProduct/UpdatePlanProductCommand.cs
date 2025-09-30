using FluentValidation;
using MediatR;
using Product.Domain.Enums;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Commands.UpdatePlanProduct
{
    public class UpdatePlanProductCommand : IRequest<GrpcPlanProductResponse>
    {
        public int Id { get; set; }
        public int? MinSeats { get; set; }
        public int? MaxSeats { get; set; }
        public decimal? PricePerSeat { get; set; }
        public Domain.Enums.BillingCycle? BillingCycle { get; set; } 
        public bool? AutoRenew { get; set; } 
        public bool? HasFreeTrial { get; set; } 
        public int? TrialPeriodInDays { get; set; }
        public string? Name { get; set; } 
        public string? Description { get; set; } 
        public string? ImageUrl { get; set; }
        public Domain.Enums.PlanProductStatus? Status { get; set; }
        public Domain.Enums.AudienceType? AudienceType { get; set; }
    }

    public class UpdatePlanProductCommandValidator : AbstractValidator<UpdatePlanProductCommand>
    {
        public UpdatePlanProductCommandValidator()
        {
            RuleFor(x => x.MinSeats)
                .GreaterThanOrEqualTo(1)
                .When(x => x.MinSeats.HasValue)
                .WithMessage("MinSeats must be greater than or equal to 1.");

            RuleFor(x => x)
                .Must(x => !x.MinSeats.HasValue || !x.MaxSeats.HasValue || x.MaxSeats >= x.MinSeats)
                .WithMessage("MaxSeats must be greater than or equal to MinSeats.");

            RuleFor(x => x.PricePerSeat)
                .GreaterThanOrEqualTo(0)
                .When(x => x.PricePerSeat.HasValue)
                .WithMessage("PricePerSeat must be non-negative.");

            RuleFor(x => x.BillingCycle)
                .IsInEnum()
                .When(x => x.BillingCycle.HasValue)
                .WithMessage("Invalid BillingCycle value.");

            RuleFor(x => x.AudienceType)
               .IsInEnum()
               .When(x => x.AudienceType.HasValue)
               .WithMessage("Invalid AudienceType value.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Invalid Status value.");

            RuleFor(x => x.TrialPeriodInDays)
                .GreaterThan(0)
                .When(x => x.HasFreeTrial == true && x.TrialPeriodInDays.HasValue)
                .WithMessage("TrialPeriodInDays must be greater than 0 when HasFreeTrial is true.");

            RuleFor(x => x.Name)
                .MaximumLength(200)
                .When(x => !string.IsNullOrEmpty(x.Name))
                .WithMessage("Name cannot exceed 200 characters.");
        }
    }
}
