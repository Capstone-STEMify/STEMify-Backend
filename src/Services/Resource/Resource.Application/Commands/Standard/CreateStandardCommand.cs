using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.Standard
{
    public class CreateStandardCommand : IRequest<Shared.Protos.Resource.Standard>
    {
        public string StandardName { get; set; }
    }
    public class CreateStandardCommandValidator : AbstractValidator<CreateStandardCommand>
    {
        public CreateStandardCommandValidator()
        {
            RuleFor(x => x.StandardName)
                .NotEmpty().WithMessage("Standard name is required.")
                .MaximumLength(255).WithMessage("Standard name must not exceed 255 characters.");
        }
    }
}
