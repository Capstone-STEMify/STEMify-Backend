using FluentValidation;
using MediatR;

namespace Cart.Application.Features.Carts.Commands
{
    public class MarkCheckedOutCartCommand : IRequest
    {
        public string UserId { get; set; }
    }

    public class MarkCheckedOutCartCommandValidator : AbstractValidator<MarkCheckedOutCartCommand>
    {
        public MarkCheckedOutCartCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required.");
        }
    }
}
