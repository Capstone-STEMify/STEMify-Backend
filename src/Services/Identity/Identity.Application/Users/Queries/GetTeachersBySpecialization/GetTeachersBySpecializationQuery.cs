using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetTeachersBySpecialization;

/// <summary>
/// Query to get teachers by their specialization
/// </summary>
public class GetTeachersBySpecializationQuery : IRequest<PagedResult<TeacherSummaryDto>>
{
    public string Specialization { get; init; } = string.Empty;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
