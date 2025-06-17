using MediatR;
using Shared.SeedWork;

namespace Identity.Application.Users.Queries.GetAllTeachers;

/// <summary>
/// Query to get all teachers with pagination
/// </summary>
public class GetAllTeachersQuery : PagingRequestParam, IRequest<GetAllTeachersResponse>
{
    public bool? IsProfileComplete { get; init; }
    public bool? HasSpecialization { get; init; }
}

/// <summary>
/// Query to search teachers by specialization
/// </summary>
public class SearchTeachersQuery : PagingRequestParam, IRequest<GetAllTeachersResponse>
{
    public string? Specialization { get; init; }
    public string? SearchTerm { get; init; }
}
