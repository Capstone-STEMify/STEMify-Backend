using FluentValidation;
using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Commands.UpdatePlan
{
    public class UpdatePlanCommand : IRequest<GrpcPlanModel>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? AccessSupportDetail { get; set; }
        public int? MaxTeacherSeats { get; set; }
        public int? MaxStudentSeats { get; set; }
        public List<int>? CurriculumIds { get; set; }
        public Product.Domain.Enums.BillingCycle? BillingCycle { get; set; }
        public int? PlanBillingCycleId { get; set; }
        public decimal? Price { get; set; }
        public bool? IsAddOn { get; set; }
    }

    public class UpdatePlanCommandValidator : AbstractValidator<UpdatePlanCommand>
    {
        public UpdatePlanCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Plan ID must be greater than 0.");

            RuleFor(x => x.Name)
                .MaximumLength(255)
                .WithMessage("Plan name must not exceed 255 characters.")
                .When(x => !string.IsNullOrEmpty(x.Name));

            RuleFor(x => x.MaxStudentSeats)
                .GreaterThan(0)
                .WithMessage("MaxStudentSeats must be greater than 0.")
                .When(x => x.MaxStudentSeats.HasValue);

            RuleFor(x => x.MaxTeacherSeats)
                .GreaterThan(0)
                .WithMessage("MaxTeacherSeats must be greater than 0.")
                .When(x => x.MaxTeacherSeats.HasValue);

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0.")
                .When(x => x.Price.HasValue);

            RuleFor(x => x.CurriculumIds)
                .Must(x => x == null || x.All(id => id > 0))
                .WithMessage("All CurriculumIds must be positive integers.")
                .When(x => x.CurriculumIds != null);

            RuleFor(x => x.PlanBillingCycleId)
                .NotNull()
                .WithMessage("PlanBillingCycleId is required when IsAddOn is true.")
                .When(x => x.IsAddOn == true);
        }
    }
}