using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Section
{
    public class UpdateSectionCommand : IRequest<SectionResponse>
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public SectionStatus Status { get; set; }
    }

    public class UpdateSectionCommandValidator : AbstractValidator<UpdateSectionCommand>
    {
        public UpdateSectionCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Section ID must be greater than 0.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.");

            RuleFor(x => x.Duration)
                .GreaterThanOrEqualTo(0).WithMessage("Duration must be 0 or greater.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status must be a valid enum value.");

            RuleFor(x => x.OrderIndex)
                .GreaterThanOrEqualTo(0).WithMessage("OrderIndex must be 0 or greater.");
        }
    }
}
