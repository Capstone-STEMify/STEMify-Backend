using Identity.Application.Commands.Auth;
using Identity.Application.Common.Interfaces;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Domain.Services;
using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Handlers.Auth;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
	private readonly IIdentityUnitOfWork _unitOfWork;
	private readonly IUserDomainService _userDomainService;
	private readonly IIdentityService _identityService;

	public CreateUserCommandHandler(
		IIdentityUnitOfWork unitOfWork,
		IUserDomainService userDomainService,
		IIdentityService identityService)
	{
		_unitOfWork = unitOfWork;
		_userDomainService = userDomainService;
		_identityService = identityService;
	}

	public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
	{
		// Validate business rules
		if (!_userDomainService.IsEmailValid(request.Email, request.UserName))
			throw new InvalidOperationException("Email không hợp lệ theo quy tắc nghiệp vụ");

		if (!_userDomainService.IsStrongPassword(request.Password))
			throw new InvalidOperationException("Mật khẩu không đủ mạnh");

		// Create value objects
		var email = Email.Create(request.Email);
		var userName = UserName.Create(request.UserName);

		// Check uniqueness
		if (!await _unitOfWork.Users.IsEmailUniqueAsync(email))
			throw new InvalidOperationException("Email đã tồn tại");

		if (!await _unitOfWork.Users.IsUserNameUniqueAsync(userName))
			throw new InvalidOperationException("Tên người dùng đã tồn tại");

		// Create domain entity
		var userId = Guid.NewGuid();
		User user = request.Role switch
		{
			UserRole.Teacher => User.CreateTeacher(userId, email, userName),
			UserRole.Student => User.CreateStudent(userId, email, userName),
			UserRole.Staff => User.CreateStaff(userId, email, userName),
			UserRole.Admin => User.CreateAdmin(userId, email, userName),
			_ => throw new ArgumentException("Invalid user role")
		};

		// Create Identity user
		var (identityResult, identityUserId) = await _identityService.CreateUserAsync(request.UserName, request.Password);
		if (!identityResult)
			throw new InvalidOperationException("Không thể tạo tài khoản đăng nhập");

		// Create profile if needed
		if (_userDomainService.IsProfileRequired(request.Role) && !string.IsNullOrEmpty(request.FullName))
		{
			var fullName = FullName.Create(request.FullName);

			if (request.Role == UserRole.Teacher)
			{
				user.CreateTeacherProfile(fullName, request.Bio, request.Specialization);
			}
			else if (request.Role == UserRole.Student && request.DateOfBirth.HasValue)
			{
				user.CreateStudentProfile(fullName, request.DateOfBirth.Value, request.Bio, request.Major);
			}
		}

		// Save to database
		await _unitOfWork.Users.CreateAsync(user);
		await _unitOfWork.SaveChangesAsync();

		return user.Id;
	}
}