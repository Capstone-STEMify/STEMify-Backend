using MediatR;

namespace Identity.Application.Users.Queries.GetStudentProfile;

/// <summary>
/// Query to get student profile by user ID
/// </summary>
public class GetStudentProfileQuery : IRequest<GetStudentProfileResponse>
{
    public Guid UserId { get; init; }
}

/// <summary>
/// Query to get current user's student profile
/// </summary>
public class GetMyStudentProfileQuery : IRequest<GetStudentProfileResponse> { }
