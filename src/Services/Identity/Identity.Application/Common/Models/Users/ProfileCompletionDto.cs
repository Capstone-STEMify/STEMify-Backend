namespace Identity.Application.Common.Models.Users;

/// <summary>
/// DTO for profile completion status
/// </summary>
public class ProfileCompletionDto
{
    public bool IsComplete { get; set; }
    public List<string> MissingFields { get; set; } = new();
    public double CompletionPercentage { get; set; }
    public string UserType { get; set; } = string.Empty;
}