using Infrastructure.Abstractions.Paging;

namespace Identity.Application.Users.Queries.GetAllTeachers;

/// <summary>
/// Response model for paginated teachers list
/// </summary>
public record GetAllTeachersResponse(
    IEnumerable<TeacherSummaryDto> Data,
    int PageNumber,
    int PageSize,
    int TotalCount
) : PageList<TeacherSummaryDto>(Data.ToList(), PageNumber, PageSize, TotalCount);

/// <summary>
/// Summary DTO for teacher in list view
/// </summary>
public class TeacherSummaryDto
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string? Specialization { get; init; }
    public bool IsProfileComplete { get; init; }
    public bool HasSpecialization { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? LastLoginAt { get; init; }
}
