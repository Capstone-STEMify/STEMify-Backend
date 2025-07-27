using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentsByAgeRange;

/// <summary>
/// Query to get students within a specific age range
/// </summary>
public class GetStudentsByAgeRangeQuery : IRequest<PagedResult<StudentSummaryDto>>
{
    public int MinAge { get; init; }
    public int MaxAge { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
