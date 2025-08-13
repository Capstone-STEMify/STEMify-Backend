namespace Identity.Application.Users.Queries.GetActiveUsersQuery;

/// <summary>
/// Response model for active users query
/// </summary>
public class GetActiveUsersResponse
{
    public int TotalActiveUsers { get; init; }
    public int ActiveStudents { get; init; }
    public int ActiveTeachers { get; init; }
    public DateTime LastUpdated { get; init; }
}
