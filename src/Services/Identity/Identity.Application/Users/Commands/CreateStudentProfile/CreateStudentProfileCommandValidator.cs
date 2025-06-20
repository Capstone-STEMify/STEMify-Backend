using FluentValidation;

namespace Identity.Application.Users.Commands.CreateStudentProfile;

/// <summary>
/// Validator for CreateStudentProfileCommand
/// </summary>
public class CreateStudentProfileCommandValidator : AbstractValidator<CreateStudentProfileCommand>
{
    public CreateStudentProfileCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .MaximumLength(50)
            .WithMessage("First name must not exceed 50 characters");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .MaximumLength(50)
            .WithMessage("Last name must not exceed 50 characters");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .WithMessage("Date of birth is required")
            .Must(BeAtLeast16YearsOld)
            .WithMessage("Student must be at least 16 years old")
            .Must(NotBeInFuture)
            .WithMessage("Date of birth cannot be in the future");

        RuleFor(x => x.Bio)
            .MaximumLength(1000)
            .WithMessage("Bio must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Bio));

        RuleFor(x => x.Major)
            .MaximumLength(200)
            .WithMessage("Major must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Major));
    }

    private bool BeAtLeast16YearsOld(DateTime dateOfBirth)
    {
        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age))
            age--;
        return age >= 16;
    }

    private bool NotBeInFuture(DateTime dateOfBirth)
    {
        return dateOfBirth <= DateTime.Today;
    }
}
