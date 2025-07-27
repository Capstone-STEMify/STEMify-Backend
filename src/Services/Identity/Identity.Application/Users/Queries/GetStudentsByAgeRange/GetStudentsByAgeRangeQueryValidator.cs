using FluentValidation;

namespace Identity.Application.Users.Queries.GetStudentsByAgeRange;

/// <summary>
/// Validator for GetStudentsByAgeRangeQuery
/// </summary>
public class GetStudentsByAgeRangeQueryValidator : AbstractValidator<GetStudentsByAgeRangeQuery>
{
    public GetStudentsByAgeRangeQueryValidator()
    {
        RuleFor(x => x.MinAge)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum age must be 0 or greater");

        RuleFor(x => x.MaxAge)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(150)
            .WithMessage("Maximum age must be between 0 and 150");

        RuleFor(x => x)
            .Must(x => x.MinAge <= x.MaxAge)
            .WithMessage("Minimum age must be less than or equal to maximum age");

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("Page size must be between 1 and 100");
    }
}
