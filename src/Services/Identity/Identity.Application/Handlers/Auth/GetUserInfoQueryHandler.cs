using Identity.Application.Common.Interfaces;
using Identity.Application.DTOs.Auth;
using Identity.Application.Queries.Auth;
using MediatR;

namespace Identity.Application.Handlers.Auth;

public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery, UserInfoDto>
{
	private readonly IIdentityUnitOfWork _unitOfWork;

	// OpenIddict scope constants (copied to avoid dependency)
	private const string EmailScope = "email";
	private const string ProfileScope = "profile";

	public GetUserInfoQueryHandler(IIdentityUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<UserInfoDto> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
	{
		var user = await _unitOfWork.Users.GetWithProfileAsync(request.UserId);
		if (user == null)
			throw new InvalidOperationException("Người dùng không tồn tại");

		var userInfo = new UserInfoDto
		{
			Sub = user.Id.ToString()
		};

		if (request.Scopes.Contains(EmailScope))
		{
			userInfo.Email = user.Email.Value;
			userInfo.EmailVerified = user.IsEmailConfirmed();
		}

		if (request.Scopes.Contains(ProfileScope))
		{
			if (user.TeacherProfile != null)
			{
				userInfo.Name = user.TeacherProfile.FullName.Value;
				userInfo.GivenName = user.TeacherProfile.FullName.Value.Split(' ').FirstOrDefault();
				userInfo.FamilyName = user.TeacherProfile.FullName.Value.Split(' ').LastOrDefault();
			}
			else if (user.StudentProfile != null)
			{
				userInfo.Name = user.StudentProfile.FullName.Value;
				userInfo.GivenName = user.StudentProfile.FullName.Value.Split(' ').FirstOrDefault();
				userInfo.FamilyName = user.StudentProfile.FullName.Value.Split(' ').LastOrDefault();
			}
			else
			{
				userInfo.Name = user.UserName.Value;
			}
		}

		return userInfo;
	}
}
