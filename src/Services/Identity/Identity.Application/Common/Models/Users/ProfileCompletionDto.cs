namespace Identity.Application.Common.Models.Users;

/// <summary>
/// DTO for profile completion status
/// </summary>
public class ProfileCompletionDto
{
    public int CompletionPercentage { get; set; }
    public int TotalFields { get; set; }
    public int CompletedFields { get; set; }
    public List<string> MissingFields { get; set; } = new();
    public bool IsComplete => CompletionPercentage == 100;
}
