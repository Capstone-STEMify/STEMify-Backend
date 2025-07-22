using MediatR;

namespace Identity.Application.Users.Queries.GetStudentAge;

/// <summary>
/// Query to get student's age by user ID
/// </summary>
public class GetStudentAgeQuery : IRequest<int>
{
    public Guid UserId { get; init; }
}