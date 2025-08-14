namespace Identity.Application.Common.Models.Users;

/// <summary>
/// Summary DTO for student information
/// </summary>
public class StudentSummaryDto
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

    // Student-specific properties
    public string? Bio { get; set; }
    public string? Major { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Age { get; set; }
    public bool IsAdult { get; set; }
    public bool IsProfileComplete { get; set; }
}
