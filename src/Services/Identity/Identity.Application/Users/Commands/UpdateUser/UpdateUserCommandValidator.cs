using FluentValidation;

namespace Identity.Application.Users.Commands.UpdateUser;

/// <summary>
/// Validator for UpdateUserCommand
/// </summary>
public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Invalid email format")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.UserName)
            .MinimumLength(3)
            .WithMessage("Username must be at least 3 characters")
            .MaximumLength(50)
            .WithMessage("Username cannot be more than 50 characters")
            .Matches(@"^[a-zA-Z0-9._-]+$")
            .WithMessage(
                "Username can only contain letters, numbers, dots, underscores and hyphens"
            )
            .When(x => !string.IsNullOrWhiteSpace(x.UserName));

        RuleFor(x => x.FullName)
            .MaximumLength(100)
            .WithMessage("Full name cannot be more than 100 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.FullName));
    }
}
