using MediatR;

namespace Identity.Application.Users.Commands.UpdateStudentMajor;

/// <summary>
/// Command to update student's major field
/// </summary>
public class UpdateStudentMajorCommand : IRequest
{
    public Guid UserId { get; init; }
    public string? Major { get; init; }
}
