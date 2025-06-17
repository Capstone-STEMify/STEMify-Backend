using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Users.Commands.CreateUser;

/// <summary>
/// Command to create a new user
/// </summary>
public class CreateUserCommand : IRequest<Guid>
{
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public UserRole Role { get; init; }
    public string? FullName { get; init; }
}
