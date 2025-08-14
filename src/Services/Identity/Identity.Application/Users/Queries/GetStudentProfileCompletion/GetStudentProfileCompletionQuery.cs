using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentProfileCompletion;

public class GetStudentProfileCompletionQuery : IRequest<ProfileCompletionDto>
{
    public Guid UserId { get; init; }
}
