using Identity.Application.Queries.Auth;
using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Handlers.Auth;

public class GetUserInfoFromClaimsQueryHandler : IRequestHandler<GetUserInfoFromClaimsQuery, UserInfoResponseDto>
{
	private readonly IIdentityService _identityService;

	// OpenIddict scope constants (copied to avoid dependency)
	private const string EmailScope = "email";
	private const string ProfileScope = "profile";
	private const string PhoneScope = "phone";
	private const string RolesScope = "roles";

	public GetUserInfoFromClaimsQueryHandler(IIdentityService identityService)
	{
		_identityService = identityService;
	}

	public async Task<UserInfoResponseDto> Handle(GetUserInfoFromClaimsQuery request, CancellationToken cancellationToken)
	{
		var response = new UserInfoResponseDto
		{
			Sub = request.SubjectId
		};

		// For now, return basic info since IIdentityService doesn't have all needed methods
		// In a real implementation, you would extend IIdentityService or create a new service
		// to get user details by ID and populate the response based on scopes

		// This is a simplified implementation - in production you would:
		// 1. Get user by SubjectId from IIdentityService
		// 2. Check each scope and populate corresponding fields
		// 3. Handle errors appropriately

		return response;
	}
}