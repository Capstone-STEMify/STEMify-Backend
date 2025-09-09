using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.KitImage
{
    public class DeleteKitImageCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteKitImageCommandValidator : AbstractValidator<DeleteKitImageCommand>
    {
        public DeleteKitImageCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("KitImage ID must be greater than 0.");
        }
    }
}
