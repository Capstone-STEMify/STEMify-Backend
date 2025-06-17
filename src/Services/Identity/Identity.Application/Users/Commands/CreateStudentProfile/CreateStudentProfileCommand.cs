using MediatR;

namespace Identity.Application.Users.Commands.CreateStudentProfile;

/// <summary>
/// Command to create student profile for authenticated user
/// </summary>
public class CreateStudentProfileCommand : IRequest<Guid>
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public DateTime DateOfBirth { get; init; }
    public string? Bio { get; init; }
    public string? Major { get; init; }
}
