using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Kit
{
    public class GetKitByIdQuery : IRequest<KitResponse>
    {
        public int Id { get; set; }

        public GetKitByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class GetKitByIdQueryValidator : AbstractValidator<GetKitByIdQuery>
    {
        public GetKitByIdQueryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID must be greater than 0.");
        }
    }
}
