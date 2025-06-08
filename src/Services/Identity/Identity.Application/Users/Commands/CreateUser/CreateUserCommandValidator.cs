using FluentValidation;
using Identity.Domain.Enums;

namespace Identity.Application.Users.Commands.CreateUser;

/// <summary>
/// Validator for CreateUserCommand
/// </summary>
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
	public CreateUserCommandValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("Email is required")
			.EmailAddress().WithMessage("Email must be a valid email address");

		RuleFor(x => x.UserName)
			.NotEmpty().WithMessage("Username is required")
			.MinimumLength(3).WithMessage("Username must be at least 3 characters")
			.MaximumLength(50).WithMessage("Username must not exceed 50 characters");

		RuleFor(x => x.Role)
			.IsInEnum().WithMessage("Role must be a valid user role");

		RuleFor(x => x.FullName)
			.MaximumLength(100).WithMessage("Full name must not exceed 100 characters")
			.When(x => !string.IsNullOrEmpty(x.FullName));
	}
}