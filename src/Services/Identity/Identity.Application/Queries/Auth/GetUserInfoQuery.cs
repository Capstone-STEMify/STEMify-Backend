using Identity.Application.DTOs.Auth;
using MediatR;

namespace Identity.Application.Queries.Auth;

public class GetUserInfoQuery : IRequest<UserInfoDto>
{
	public Guid UserId { get; set; }
	public IEnumerable<string> Scopes { get; set; } = Array.Empty<string>();
}