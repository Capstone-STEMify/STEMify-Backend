using FluentValidation;

namespace Identity.Application.Users.Commands.UpdateStudentProfile;

/// <summary>
/// Validator for UpdateStudentProfileCommand
/// </summary>
public class UpdateStudentProfileCommandValidator : AbstractValidator<UpdateStudentProfileCommand>
{
    public UpdateStudentProfileCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");

        RuleFor(x => x.FirstName)
            .MaximumLength(50)
            .WithMessage("First name must not exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(50)
            .WithMessage("Last name must not exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.LastName));

        RuleFor(x => x.DateOfBirth)
            .Must(BeAtLeast16YearsOld)
            .WithMessage("Student must be at least 16 years old")
            .Must(NotBeInFuture)
            .WithMessage("Date of birth cannot be in the future")
            .When(x => x.DateOfBirth.HasValue);

        RuleFor(x => x.Bio)
            .MaximumLength(1000)
            .WithMessage("Bio must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Bio));

        RuleFor(x => x.Major)
            .MaximumLength(200)
            .WithMessage("Major must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Major));
    }

    private bool BeAtLeast16YearsOld(DateTime? dateOfBirth)
    {
        if (!dateOfBirth.HasValue)
            return true;

        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Value.Year;
        if (dateOfBirth.Value.Date > today.AddYears(-age))
            age--;
        return age >= 16;
    }

    private bool NotBeInFuture(DateTime? dateOfBirth)
    {
        if (!dateOfBirth.HasValue)
            return true;
        return dateOfBirth.Value <= DateTime.Today;
    }
}
