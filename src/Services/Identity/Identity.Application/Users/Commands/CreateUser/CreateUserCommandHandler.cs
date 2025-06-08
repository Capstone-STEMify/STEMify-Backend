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

	public CreateUserCommandHandler(IIdentityUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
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

		// Create user based on role
		var userId = Guid.NewGuid();
		User user;

		if (request.Role == UserRole.Teacher)
		{
			user = User.CreateTeacher(userId, email, userName);
		}
		else
		{
			user = User.CreateStudent(userId, email, userName);
		}

		// Add to repository
		await _unitOfWork.Users.CreateAsync(user);
		await _unitOfWork.CommitAsync();

		return user.Id;
	}
}