using MediatR;

namespace Identity.Application.Users.Commands.UpdateTeacherSpecialization;

/// <summary>
/// Command to update teacher specialization
/// </summary>
public class UpdateTeacherSpecializationCommand : IRequest
{
    public Guid UserId { get; set; }
    public string? Specialization { get; init; }
}
