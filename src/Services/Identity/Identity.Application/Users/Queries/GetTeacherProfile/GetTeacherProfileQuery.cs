using MediatR;

namespace Identity.Application.Users.Queries.GetTeacherProfile;

/// <summary>
/// Query to get teacher profile by user ID
/// </summary>
public class GetTeacherProfileQuery : IRequest<GetTeacherProfileResponse>
{
    public Guid UserId { get; init; }
}

/// <summary>
/// Query to get current user's teacher profile
/// </summary>
public class GetMyTeacherProfileQuery : IRequest<GetTeacherProfileResponse> { }
