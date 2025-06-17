using Infrastructure.Abstractions.Paging;

namespace Identity.Application.Users.Queries.GetAllStudents;

/// <summary>
/// Response model for paginated students list
/// </summary>
public record GetAllStudentsResponse(
    IEnumerable<StudentSummaryDto> Data,
    int PageNumber,
    int PageSize,
    int TotalCount
) : PageList<StudentSummaryDto>(Data.ToList(), PageNumber, PageSize, TotalCount);

/// <summary>
/// Summary DTO for student in list view
/// </summary>
public class StudentSummaryDto
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public DateTime DateOfBirth { get; init; }
    public int Age { get; init; }
    public string? Major { get; init; }
    public bool IsProfileComplete { get; init; }
    public bool HasMajor { get; init; }
    public bool IsAdult { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? LastLoginAt { get; init; }
}
