using FluentValidation;

namespace Identity.Application.Users.Commands.CreateTeacherProfile;

/// <summary>
/// Validator for CreateTeacherProfileCommand
/// </summary>
public class CreateTeacherProfileCommandValidator : AbstractValidator<CreateTeacherProfileCommand>
{
    public CreateTeacherProfileCommandValidator()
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

        RuleFor(x => x.Bio)
            .MaximumLength(1000)
            .WithMessage("Bio must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Bio));

        RuleFor(x => x.Specialization)
            .MaximumLength(200)
            .WithMessage("Specialization must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Specialization));
    }
}
