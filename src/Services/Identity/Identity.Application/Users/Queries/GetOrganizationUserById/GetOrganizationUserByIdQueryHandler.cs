using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.ReadModels;
using Identity.Domain.Enums;
using Identity.Application.Users.Queries.GetOrganizationUsersByOrganizationId;
using MediatR;

namespace Identity.Application.Users.Queries.GetOrganizationUserById;

public sealed class GetOrganizationUserByIdQueryHandler
    : IRequestHandler<GetOrganizationUserByIdQuery, OrganizationUserGroupedDto?>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IOrganizationUserLicenseReadRepository _licenseReadRepository;

    public GetOrganizationUserByIdQueryHandler(
        IOrganizationUserRepository organizationUserRepository,
        IOrganizationUserLicenseReadRepository licenseReadRepository)
    {
        _organizationUserRepository = organizationUserRepository;
        _licenseReadRepository = licenseReadRepository;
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

        var licenseProjection = await _licenseReadRepository.GetByOrganizationUserIdAsync(
            orgUser.Id,
            cancellationToken);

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
                    LicenseType = ResolveLicenseType(orgUser.OrganizationRole, licenseProjection),
                    LicenseAssignmentId = null,
                    SubscriptionOrderId = ResolveSubscriptionId(orgUser.OrganizationRole, licenseProjection),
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

    private static string ResolveLicenseType(
        OrganizationRole role,
        OrganizationUserLicenseReadModel? projection)
    {
        // License type is still aligned with organization role; projection is used
        // mainly for subscription identifiers and active flags.
        return role.ToString();
    }

    private static int? ResolveSubscriptionId(
        OrganizationRole role,
        OrganizationUserLicenseReadModel? projection)
    {
        if (projection is null)
        {
            return null;
        }

        return role switch
        {
            OrganizationRole.Student => projection.ActiveStudentSubscriptionOrderId,
            OrganizationRole.Teacher => projection.ActiveTeacherSubscriptionOrderId,
            OrganizationRole.OrganizationAdmin => projection.ActiveAdminSubscriptionOrderId,
            _ => null
        };
    }
}


