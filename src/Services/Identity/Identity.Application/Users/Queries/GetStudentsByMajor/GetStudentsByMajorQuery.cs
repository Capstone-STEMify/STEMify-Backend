using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentsByMajor;

/// <summary>
/// Query to get students by major with pagination
/// </summary>
public class GetStudentsByMajorQuery : IRequest<PagedResult<StudentSummaryDto>>
{
    public string Major { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
