using FluentValidation;
using MediatR;

namespace Product.Application.Features.Plans.Commands.CreatePlan
{
    public class CreatePlanCommand : IRequest<Shared.Protos.Product.GrpcPlanModel>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AccessSupportDetail { get; set; }
        public int CurriculumCount { get; set; }
        public int MinStudentSeats { get; set; }
        public int MaxStudentSeats { get; set; }
        public List<int> CurriculumIds { get; set; } = new();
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
        }
    }
}