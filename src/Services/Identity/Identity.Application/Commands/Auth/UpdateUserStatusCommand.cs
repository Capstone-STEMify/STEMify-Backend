using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Commands.Auth;

public class UpdateUserStatusCommand : IRequest<bool>
{
	public Guid UserId { get; set; }
	public UserStatus NewStatus { get; set; }
	public string? UpdatedBy { get; set; }
	public string? Reason { get; set; }
}