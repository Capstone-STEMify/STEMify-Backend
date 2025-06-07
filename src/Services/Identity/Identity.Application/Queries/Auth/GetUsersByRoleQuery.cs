using Identity.Application.DTOs.Auth;
using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Queries.Auth;

public class GetUsersByRoleQuery : IRequest<IEnumerable<UserSummaryDto>>
{
	public UserRole Role { get; set; }
	public int Page { get; set; } = 1;
	public int PageSize { get; set; } = 20;
}

public class UserSummaryDto
{
	public Guid Id { get; set; }
	public string Email { get; set; } = string.Empty;
	public string UserName { get; set; } = string.Empty;
	public UserRole Role { get; set; }
	public UserStatus Status { get; set; }
	public DateTime CreatedAt { get; set; }
	public string? FullName { get; set; }
}