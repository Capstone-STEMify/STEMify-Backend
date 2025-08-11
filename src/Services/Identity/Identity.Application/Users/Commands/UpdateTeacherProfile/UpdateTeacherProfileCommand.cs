using MediatR;

namespace Identity.Application.Users.Commands.UpdateTeacherProfile;

/// <summary>
/// Command to update teacher profile for authenticated user
/// </summary>
public class UpdateTeacherProfileCommand : IRequest
{
    public Guid UserId { get; set; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Bio { get; init; }
    public string? Specialization { get; init; }
}
