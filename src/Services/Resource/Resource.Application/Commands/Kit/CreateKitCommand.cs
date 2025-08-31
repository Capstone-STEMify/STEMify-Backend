using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Kit
{
    public class CreateKitCommand : IRequest<KitResponse>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class CreateKitCommandValidator : AbstractValidator<CreateKitCommand>
    {
        public CreateKitCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Kit name is required.")
                .MaximumLength(255)
                .WithMessage("Kit name must not exceed 255 characters.");
        }
    }
}
