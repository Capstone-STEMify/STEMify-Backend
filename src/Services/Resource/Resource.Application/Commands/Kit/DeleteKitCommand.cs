using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.Kit
{
    public class DeleteKitCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteKitCommandValidator : AbstractValidator<DeleteKitCommand>
    {
        public DeleteKitCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Kit ID must be greater than 0.");
        }
    }
}
