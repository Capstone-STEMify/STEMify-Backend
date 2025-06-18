using MediatR;

namespace Identity.Application.Users.Commands.CreateTeacherProfile;

/// <summary>
/// Command to create teacher profile for authenticated user
/// </summary>
public class CreateTeacherProfileCommand : IRequest<Guid>
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Bio { get; init; }
    public string? Specialization { get; init; }
}
