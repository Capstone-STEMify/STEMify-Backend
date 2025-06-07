using Identity.Application.DTOs.Auth;
using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Commands.Auth;

public class CreateUserCommand : IRequest<Guid>
{
	public string Email { get; set; } = string.Empty;
	public string UserName { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;
	public UserRole Role { get; set; }
	public string? FullName { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string? Bio { get; set; }
	public string? Specialization { get; set; }
	public string? Major { get; set; }
}