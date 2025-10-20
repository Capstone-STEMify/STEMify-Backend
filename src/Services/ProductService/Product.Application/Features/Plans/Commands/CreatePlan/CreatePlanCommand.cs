using FluentValidation;
using MediatR;
using Product.Domain.Enums;

namespace Product.Application.Features.Plans.Commands.CreatePlan
{
    public class CreatePlanCommand : IRequest<Shared.Protos.Product.GrpcPlanModel>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AccessSupportDetail { get; set; }
        public int MaxTeacherSeats { get; set; }
        public int MaxStudentSeats { get; set; }
        public List<int> CurriculumIds { get; set; } = new();
        public BillingCycle BillingCycle { get; set; }
        public int? PlanBillingCycleId { get; set; }
        public decimal Price { get; set; }
        public bool IsAddOn { get; set; } = false;
    }

    public class CreatePlanCommandValidator : AbstractValidator<CreatePlanCommand>
    {
        public CreatePlanCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Plan name is required.")
                .MaximumLength(255)
                .WithMessage("Plan name must not exceed 255 characters.");

            RuleFor(x => x.MaxStudentSeats)
                .GreaterThan(0)
                .WithMessage("MaxStudentSeats must be greater than 0.");

            RuleFor(x => x.MaxTeacherSeats)
                .GreaterThan(0)
                .WithMessage("MaxTeacherSeats must be greater than 0.");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0.");

            RuleFor(x => x.CurriculumIds)
                .Must(x => x == null || x.All(id => id > 0))
                .WithMessage("All CurriculumIds must be positive integers.");

            RuleFor(x => x.IsAddOn)
                .Must((cmd, isAddOn) => !isAddOn || cmd.PlanBillingCycleId.HasValue)
                .WithMessage("PlanBillingCycleId is required when IsAddOn is true.");

            RuleFor(x => x.BillingCycle)
                .Must((cmd, billingCycle) => !cmd.IsAddOn || (billingCycle == BillingCycle.Annual || billingCycle == BillingCycle.Semiannual))
                .WithMessage("Valid BillingCycle is required for addons.");
        }
    }
}