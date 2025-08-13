namespace Identity.Application.Users.Queries.GetTeacherProfile;

/// <summary>
/// Response model for teacher profile queries
/// </summary>
public class GetTeacherProfileResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
    public DateTime DateOfBirth { get; init; }
    public string? Bio { get; init; }
    public string? Specialization { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public DateTime? LastLoginAt { get; init; }
    public bool IsProfileComplete { get; init; }
    public bool HasSpecialization { get; init; }
}
