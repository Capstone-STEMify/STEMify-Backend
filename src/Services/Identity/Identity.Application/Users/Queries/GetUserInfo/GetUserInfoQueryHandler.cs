using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Entities;
using Contracts.Common.Interfaces;
using MediatR;
using Identity.Application.Common.Models.Auth;

namespace Identity.Application.Users.Queries.GetUserInfo;

/// <summary>
/// Handler for GetUserInfoQuery using Generic UnitOfWork + Specification Pattern
/// </summary>
public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery, UserInfoDto>
{
	// ✅ NEW: Use Generic UnitOfWork instead of specific repositories
	private readonly IUnitOfWork _unitOfWork;

	public GetUserInfoQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<UserInfoDto> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
	{
		// ✅ NEW: Use Specification with include
		var spec = new UserWithProfileSpecification(request.UserId);
		var user = await _unitOfWork.Repository<User, Guid>()
			.GetEntityWithSpecAsync(spec);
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