using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Models.Auth;
using Identity.Domain.Entities;
using MediatR;

namespace Identity.Application.Users.Queries.GetUserInfo;

/// <summary>
/// Handler for GetUserInfoQuery using Identity UnitOfWork + Specification Pattern
/// </summary>
public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery, UserInfoDto>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetUserInfoQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserInfoDto> Handle(
        GetUserInfoQuery request,
        CancellationToken cancellationToken
    )
    {
        // Use repository to get user with TPT inheritance
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
        if (user == null)
            throw new NotFoundException($"User with ID {request.UserId} not found");

        var userInfo = new UserInfoDto
        {
            Sub = user.Id.ToString(),
            Email = user.Email ?? string.Empty,
            EmailVerified = user.IsEmailConfirmed(),
            Name = user.FullName,
            GivenName = user.FirstName,
            FamilyName = user.LastName,
            UserType = user.Role.ToString().ToLowerInvariant()
        };

        // Add type-specific information based on user type
        switch (user)
        {
            case Teacher teacher:
                userInfo.Specialization = teacher.Specialization;
                userInfo.Bio = teacher.Bio;
                break;
            case Student student:
                userInfo.Major = student.Major;
                userInfo.Bio = student.Bio;
                userInfo.Age = student.GetAge();
                break;
        }

        return userInfo;
    }
}
