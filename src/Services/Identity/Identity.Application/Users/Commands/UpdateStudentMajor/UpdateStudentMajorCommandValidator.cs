using FluentValidation;

namespace Identity.Application.Users.Commands.UpdateStudentMajor;

/// <summary>
/// Validator for UpdateStudentMajorCommand
/// </summary>
public class UpdateStudentMajorCommandValidator : AbstractValidator<UpdateStudentMajorCommand>
{
    public UpdateStudentMajorCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");

        RuleFor(x => x.Major)
            .MaximumLength(200)
            .WithMessage("Major must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Major));
    }
}
