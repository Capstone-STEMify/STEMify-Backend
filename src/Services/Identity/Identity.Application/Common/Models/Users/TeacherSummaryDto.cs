namespace Identity.Application.Common.Models.Users;

/// <summary>
/// Summary DTO for teacher information
/// </summary>
public class TeacherSummaryDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Teacher-specific properties
    public string? Bio { get; set; }
    public string? Specialization { get; set; }
    public bool IsProfileComplete { get; set; }
}
