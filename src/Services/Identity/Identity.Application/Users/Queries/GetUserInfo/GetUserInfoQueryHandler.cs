using Identity.Application.Common.Interfaces;
using Identity.Application.DTOs.Auth;
using MediatR;

namespace Identity.Application.Users.Queries.GetUserInfo;

/// <summary>
/// Handler for GetUserInfoQuery
/// </summary>
public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery, UserInfoDto>
{
	private readonly IIdentityUnitOfWork _unitOfWork;

	public GetUserInfoQueryHandler(IIdentityUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<UserInfoDto> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
	{
		var user = await _unitOfWork.Users.GetWithProfileAsync(request.UserId);
		if (user == null)
			throw new InvalidOperationException("User not found");

		var userInfo = new UserInfoDto
		{
			Sub = user.Id.ToString(),
			Email = user.Email.Value,
			EmailVerified = user.IsEmailConfirmed()
		};

		// Always include profile info for this query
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

		return userInfo;
	}
}