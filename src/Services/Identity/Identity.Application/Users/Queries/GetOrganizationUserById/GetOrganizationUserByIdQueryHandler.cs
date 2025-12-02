using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Users.Queries.GetOrganizationUsersByOrganizationId;
using MediatR;

namespace Identity.Application.Users.Queries.GetOrganizationUserById;

public sealed class GetOrganizationUserByIdQueryHandler
    : IRequestHandler<GetOrganizationUserByIdQuery, OrganizationUserGroupedDto?>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;

    public GetOrganizationUserByIdQueryHandler(IOrganizationUserRepository organizationUserRepository)
    {
        _organizationUserRepository = organizationUserRepository;
    }

    public async Task<OrganizationUserGroupedDto?> Handle(
        GetOrganizationUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var orgUsers = await _organizationUserRepository.GetByIdsAsync(
            new List<Guid> { request.OrganizationUserId },
            cancellationToken);

        var orgUser = orgUsers.FirstOrDefault();
        if (orgUser == null || orgUser.User == null)
        {
            return null;
        }

        var user = orgUser.User;
        var fullName = !string.IsNullOrWhiteSpace(user.FullName)
            ? user.FullName
            : $"{user.FirstName} {user.LastName}".Trim();

        var dto = new OrganizationUserGroupedDto
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            FullName = fullName,
            FirstName = user.FirstName ?? string.Empty,
            LastName = user.LastName ?? string.Empty,
            LastLoginAt = user.LastLoginAt,
            Subscriptions =
            {
                new SubscriptionInfoDto
                {
                    OrganizationUserId = orgUser.Id,
                    OrganizationId = orgUser.OrganizationId,
                    OrganizationRole = orgUser.OrganizationRole.ToString(),
                    LicenseType = orgUser.LicenseType ?? string.Empty,
                    LicenseAssignmentId = orgUser.LicenseAssignmentId,
                    SubscriptionOrderId = orgUser.SubscriptionOrderId,
                    IsActive = orgUser.IsActive,
                    JoinedAt = orgUser.JoinedAt,
                    ClassId = orgUser.ClassId,
                    Bio = orgUser.Bio,
                    StudentDateOfBirth = orgUser.StudentDateOfBirth,
                    StudentMajor = orgUser.StudentMajor,
                    TeacherSpecialization = orgUser.TeacherSpecialization
                }
            }
        };

        return dto;
    }
}


