using FluentValidation;
using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct
{
    public class CreateEducationalProductCommand : IRequest<GrpcEducationalProductResponse>
    {
        public string CreatedByUserId { get; set; } = string.Empty;
        public int ResourceId { get; set; }
        public Domain.Enums.ResourceType ResourceType { get; set; }
        public decimal Price { get; set; }
    }

    public class CreateEducationalProductCommandValidator : AbstractValidator<CreateEducationalProductCommand>
    {
        public CreateEducationalProductCommandValidator()
        {
            RuleFor(x => x.CreatedByUserId)
                .NotEmpty().WithMessage("CreatedByUserId is required.")
                .Must(BeAValidGuid).WithMessage("CreatedByUserId must be a valid GUID.");

            RuleFor(x => x.ResourceId)
                .GreaterThan(0).WithMessage("ResourceId must be a positive integer.");

            RuleFor(x => x.ResourceType)
                .IsInEnum().WithMessage("Invalid ResourceType.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be non-negative.");
        }

        private bool BeAValidGuid(string value)
        {
            return Guid.TryParse(value, out _);
        }
    }
}
