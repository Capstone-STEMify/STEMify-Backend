using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.SearchStudents;

/// <summary>
/// Query to search students by major and search term
/// </summary>
public class SearchStudentsQuery : IRequest<PagedResult<StudentSummaryDto>>
{
    public string? Major { get; init; }
    public string? SearchTerm { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
