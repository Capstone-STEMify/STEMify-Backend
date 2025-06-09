using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Entities;
using Contracts.Common.Interfaces;
using MediatR;
using Identity.Application.Common.Models.Auth;

namespace Identity.Application.Users.Queries.GetUserInfoFromClaims;

/// <summary>
/// Handler for GetUserInfoFromClaimsQuery using Generic UnitOfWork + Specification Pattern
/// </summary>
public class GetUserInfoFromClaimsQueryHandler : IRequestHandler<GetUserInfoFromClaimsQuery, UserInfoResponseDto>
{
	// ✅ NEW: Use Generic UnitOfWork instead of specific repositories
	private readonly IUnitOfWork _unitOfWork;

	public GetUserInfoFromClaimsQueryHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<UserInfoResponseDto> Handle(GetUserInfoFromClaimsQuery request, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(request.SubjectId))
			throw new InvalidOperationException("Subject claim not found in access token");

		if (!Guid.TryParse(request.SubjectId, out var userId))
			throw new InvalidOperationException("Invalid subject claim format");

		// ✅ NEW: Use Specification with include
		var spec = new UserWithProfileSpecification(userId);
		var user = await _unitOfWork.Repository<User, Guid>()
			.GetEntityWithSpecAsync(spec);
		if (user == null)
			throw new InvalidOperationException("User not found");

		var response = new UserInfoResponseDto
		{
			Sub = user.Id.ToString()
		};

		// Include claims based on scopes
		if (request.Scopes.Contains("email"))
		{
			response.Email = user.Email.Value;
		}

		if (request.Scopes.Contains("profile"))
		{
			if (user.TeacherProfile != null)
			{
				response.Name = user.TeacherProfile.FullName.Value;
				var nameParts = user.TeacherProfile.FullName.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
				response.GivenName = nameParts.FirstOrDefault();
				response.FamilyName = nameParts.Length > 1 ? nameParts.LastOrDefault() : null;
			}
			else if (user.StudentProfile != null)
			{
				response.Name = user.StudentProfile.FullName.Value;
				var nameParts = user.StudentProfile.FullName.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
				response.GivenName = nameParts.FirstOrDefault();
				response.FamilyName = nameParts.Length > 1 ? nameParts.LastOrDefault() : null;
			}
			else
			{
				response.Name = user.UserName.Value;
			}
		}

		if (request.Scopes.Contains("phone"))
		{
			// Add phone number logic if available
		}

		if (request.Scopes.Contains("roles"))
		{
			response.Roles = new[] { user.Role.ToString() };
		}

		return response;
	}
}