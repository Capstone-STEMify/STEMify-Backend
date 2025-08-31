using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Kit
{
    public class UpdateKitCommand : IRequest<KitResponse>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateKitCommandValidator : AbstractValidator<UpdateKitCommand>
    {
        public UpdateKitCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Kit ID must be greater than 0.");
        }
    }
}
