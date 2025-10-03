using FluentValidation;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Queries
{
    public class GetCartQuery : IRequest<CartResponse>
    {
        public string UserId { get; set; }
    }

    public class GetCartQueryValidator : AbstractValidator<GetCartQuery>
    {
        public GetCartQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required.");
        }
    }
}
