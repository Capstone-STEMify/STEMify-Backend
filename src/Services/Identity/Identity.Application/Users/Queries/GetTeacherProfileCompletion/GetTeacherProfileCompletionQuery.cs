using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetTeacherProfileCompletion;

public class GetTeacherProfileCompletionQuery : IRequest<ProfileCompletionDto>
{
    public Guid UserId { get; init; }
}
