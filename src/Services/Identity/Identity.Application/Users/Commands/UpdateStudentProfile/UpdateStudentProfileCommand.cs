using MediatR;

namespace Identity.Application.Users.Commands.UpdateStudentProfile;

/// <summary>
/// Command to update student profile for authenticated user
/// </summary>
public class UpdateStudentProfileCommand : IRequest
{
    public Guid UserId { get; set; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public DateTime? DateOfBirth { get; init; }
    public string? Bio { get; init; }
    public string? Major { get; init; }
}
