using MediatR;

namespace Identity.Application.Users.Commands.UpdateUser;

/// <summary>
/// Command to update user information
/// </summary>
public class UpdateUserCommand : IRequest<bool>
{
    public Guid UserId { get; init; }
    public string? Email { get; init; }
    public string? UserName { get; init; }
    public string? FullName { get; init; }
}
