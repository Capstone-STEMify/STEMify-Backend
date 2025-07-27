using FluentValidation;

namespace Identity.Application.Users.Queries.SearchStudents;

/// <summary>
/// Validator for SearchStudentsQuery
/// </summary>
public class SearchStudentsQueryValidator : AbstractValidator<SearchStudentsQuery>
{
    public SearchStudentsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("Page size must be between 1 and 100");

        RuleFor(x => x.Major)
            .MaximumLength(200)
            .WithMessage("Major must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Major));

        RuleFor(x => x.SearchTerm)
            .MaximumLength(100)
            .WithMessage("Search term must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.SearchTerm));
    }
}
