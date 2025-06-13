using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.Category
{
    public class CreateCategoryCommand : IRequest<Shared.Protos.Resource.Category>
    {
        public string CategoryName { get; set; }
        public string Slug { get; set; }
    }
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(100).WithMessage("Category name must not exceed 100 characters.");

            RuleFor(x => x.Slug)
                .NotEmpty().WithMessage("Slug is required.")
                .MaximumLength(100).WithMessage("Slug must not exceed 100 characters.");
        }
    }
}
