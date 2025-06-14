using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Models.Auth;
using Identity.Application.Common.Specifications;
using MediatR;

namespace Identity.Application.Users.Queries.GetUserInfoFromClaims;

/// <summary>
/// Handler for GetUserInfoFromClaimsQuery using Identity UnitOfWork + Specification Pattern
/// </summary>
public class GetUserInfoFromClaimsQueryHandler : IRequestHandler<GetUserInfoFromClaimsQuery, UserInfoResponseDto>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetUserInfoFromClaimsQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserInfoResponseDto> Handle(GetUserInfoFromClaimsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.SubjectId))
            throw new InvalidOperationException("Subject claim not found in access token");

        if (!Guid.TryParse(request.SubjectId, out var userId))
            throw new InvalidOperationException("Invalid subject claim format");

        // Use Specification with include
        var spec = new UserWithProfileSpecification(userId);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(spec, cancellationToken);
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
                response.GivenName = user.TeacherProfile.FullName.Value.Split(' ').FirstOrDefault();
                response.FamilyName = user.TeacherProfile.FullName.Value.Split(' ').LastOrDefault();
            }
            else if (user.StudentProfile != null)
            {
                response.Name = user.StudentProfile.FullName.Value;
                response.GivenName = user.StudentProfile.FullName.Value.Split(' ').FirstOrDefault();
                response.FamilyName = user.StudentProfile.FullName.Value.Split(' ').LastOrDefault();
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