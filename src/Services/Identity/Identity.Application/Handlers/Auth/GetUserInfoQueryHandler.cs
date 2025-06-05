//using Identity.Application.Common.Interfaces;
//using Identity.Application.DTOs.Auth;
//using Identity.Application.Queries.Auth;
//using MediatR;
//using static OpenIddict.Abstractions.OpenIddictConstants;

//namespace Identity.Application.Handlers.Auth;

//public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery, UserInfoDto>
//{
//	private readonly IIdentityService _identityService;

//	public GetUserInfoQueryHandler(IIdentityService identityService)
//	{
//		_identityService = identityService;
//	}

//	public async Task<UserInfoDto> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
//	{
//		var userName = await _identityService.GetUserNameAsync(request.UserId);

//		var userInfo = new UserInfoDto
//		{
//			Sub = request.UserId
//		};

//		if (request.Scopes.Contains(Scopes.Email))
//		{
//			// In a real scenario, you'd get this from your user service
//			userInfo.Email = userName; // Assuming username is email
//			userInfo.EmailVerified = true; // You'd check this from your user data
//		}

//		if (request.Scopes.Contains(Scopes.Profile))
//		{
//			userInfo.Name = userName;
//			// Add other profile information as needed
//		}

//		return userInfo;
//	}
//}