using FluentValidation;
using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Commands.UpdateEducationalProduct
{
    public class UpdateEducationalProductCommand : IRequest<GrpcEducationalProductResponse>
    {
        public int Id { get; set; }
        public decimal? Price { get; set; }
        public EducationalProductStatus? Status { get; set; }
    }

    public class UpdateEducationalProductCommandValidator : AbstractValidator<UpdateEducationalProductCommand>
    {
        public UpdateEducationalProductCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be a positive integer.");

            RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).When(x => x.Price.HasValue)
            .WithMessage("Price must be non-negative.");

            RuleFor(x => x.Status)
                .IsInEnum().When(x => x.Status.HasValue)
                .WithMessage("Invalid Status.");
        }
    }
}
