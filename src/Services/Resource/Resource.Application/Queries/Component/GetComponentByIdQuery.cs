using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Component
{
    public class GetComponentByIdQuery : IRequest<ComponentResponse>
    {
        public int Id { get; set; }

        public GetComponentByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class GetComponentByIdQueryValidator : AbstractValidator<GetComponentByIdQuery>
    {
        public GetComponentByIdQueryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID must be greater than 0.");
        }
    }
}
