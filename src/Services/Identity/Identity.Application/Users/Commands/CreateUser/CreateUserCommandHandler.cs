using Identity.Application.Common.Interfaces;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Users.Commands.CreateUser;

/// <summary>
/// Handler for CreateUserCommand
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
	private readonly IIdentityUnitOfWork _unitOfWork;
	private readonly IIdentityService _identityService;

	public CreateUserCommandHandler(IIdentityUnitOfWork unitOfWork, IIdentityService identityService)
	{
		_unitOfWork = unitOfWork;
		_identityService = identityService;
	}

	public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
	{
		// Create value objects
		var email = Email.Create(request.Email);
		var userName = UserName.Create(request.UserName);

		// Check uniqueness
		var isEmailUnique = await _unitOfWork.Users.IsEmailUniqueAsync(email);
		if (!isEmailUnique)
			throw new InvalidOperationException("Email already exists");

		var isUserNameUnique = await _unitOfWork.Users.IsUserNameUniqueAsync(userName);
		if (!isUserNameUnique)
			throw new InvalidOperationException("Username already exists");

		// Create ASP.NET Identity user with password
		var (result, identityUserId) = await _identityService.CreateUserAsync(request.Email, request.Password);
		if (!result)
			throw new InvalidOperationException("Failed to create ASP.NET Identity user");

		// Parse the identity user ID
		if (!Guid.TryParse(identityUserId, out var userId))
			throw new InvalidOperationException("Invalid user ID returned from Identity service");

		// Create domain user with the same ID
		User user = request.Role switch
		{
			UserRole.Teacher => User.CreateTeacher(userId, email, userName),
			UserRole.Student => User.CreateStudent(userId, email, userName),
			_ => throw new ArgumentOutOfRangeException(nameof(request.Role), "Unsupported role")
		};

		try
		{
			// Add to domain repository
			await _unitOfWork.Users.CreateAsync(user);
			await _unitOfWork.CommitAsync();

			return user.Id;
		}
		catch
		{
			// If domain user creation fails, cleanup the ASP.NET Identity user
			await _identityService.DeleteUserAsync(identityUserId);
			throw;
		}
	}
}