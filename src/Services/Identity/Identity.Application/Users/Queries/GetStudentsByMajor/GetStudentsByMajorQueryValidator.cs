using FluentValidation;

namespace Identity.Application.Users.Queries.GetStudentsByMajor;

/// <summary>
/// Validator for GetStudentsByMajorQuery
/// </summary>
public class GetStudentsByMajorQueryValidator : AbstractValidator<GetStudentsByMajorQuery>
{
    public GetStudentsByMajorQueryValidator()
    {
        RuleFor(x => x.Major)
            .MaximumLength(200)
            .WithMessage("Major must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Major));

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("Page size must be between 1 and 100");
    }
}
