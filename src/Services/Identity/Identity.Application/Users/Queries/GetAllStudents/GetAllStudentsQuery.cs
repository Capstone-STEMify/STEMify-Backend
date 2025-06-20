using MediatR;
using Shared.SeedWork;

namespace Identity.Application.Users.Queries.GetAllStudents;

/// <summary>
/// Query to get all students with pagination
/// </summary>
public class GetAllStudentsQuery : PagingRequestParam, IRequest<GetAllStudentsResponse>
{
    public bool? IsProfileComplete { get; init; }
    public bool? HasMajor { get; init; }
    public bool? IsAdult { get; init; }
}

/// <summary>
/// Query to search students by major
/// </summary>
public class SearchStudentsQuery : PagingRequestParam, IRequest<GetAllStudentsResponse>
{
    public string? Major { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Query to get students by age range
/// </summary>
public class GetStudentsByAgeRangeQuery : PagingRequestParam, IRequest<GetAllStudentsResponse>
{
    public int? MinAge { get; init; }
    public int? MaxAge { get; init; }
}
