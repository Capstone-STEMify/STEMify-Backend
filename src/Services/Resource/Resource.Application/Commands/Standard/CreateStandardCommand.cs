using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Standard
{
    public class CreateStandardCommand : IRequest<StandardResponse>
    {
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string StandardName { get; set; } = string.Empty;
    }

    public class CreateStandardCommandValidator : AbstractValidator<CreateStandardCommand>
    {
        public CreateStandardCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Standard code is required.")
                .MaximumLength(50)
                .WithMessage("Standard code must not exceed 50 characters.");
        }
    }
}
