using MediatR;

namespace Identity.Application.Users.Queries.GetStudentAge;

/// <summary>
/// Query to get student's age using Student.GetAge() method
/// </summary>
public class GetStudentAgeQuery : IRequest<int>
{
    public Guid UserId { get; init; }
}
