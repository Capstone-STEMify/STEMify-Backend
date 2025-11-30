using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using MediatR;

namespace Identity.Application.Users.Queries.GetOrganizationUsersByOrganizationId;

public class GetOrganizationUsersByOrganizationIdQueryHandler
    : IRequestHandler<GetOrganizationUsersByOrganizationIdQuery, PagedResult<OrganizationUserGroupedDto>>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;

    public GetOrganizationUsersByOrganizationIdQueryHandler(IOrganizationUserRepository organizationUserRepository)
    {
        _organizationUserRepository = organizationUserRepository;
    }

    public async Task<PagedResult<OrganizationUserGroupedDto>> Handle(
        GetOrganizationUsersByOrganizationIdQuery request,
        CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0)
        {
            return new PagedResult<OrganizationUserGroupedDto>(
                Enumerable.Empty<OrganizationUserGroupedDto>(),
                0,
                request.PageNumber,
                request.PageSize);
        }

        var (userIds, totalUniqueUsers) = await _organizationUserRepository.GetDistinctUserIdsByOrganizationAsync(
            request.OrganizationId,
            request.ActiveOnly,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        if (userIds.Count == 0)
        {
            return new PagedResult<OrganizationUserGroupedDto>(
                Enumerable.Empty<OrganizationUserGroupedDto>(),
                totalUniqueUsers,
                request.PageNumber,
                request.PageSize);
        }


        var organizationUsers = await _organizationUserRepository.GetSubscriptionsForUsersAsync(
            request.OrganizationId,
            userIds,
            request.ActiveOnly,
            cancellationToken);

        var groupedByUser = organizationUsers
            .Where(ou => ou.User != null)
            .GroupBy(ou => ou.UserId)
            .Select(g =>
            {
                var firstOrgUser = g.First();
                var user = firstOrgUser.User!;
                var fullName = !string.IsNullOrWhiteSpace(user.FullName)
                    ? user.FullName
                    : $"{user.FirstName} {user.LastName}".Trim();

                return new OrganizationUserGroupedDto
                {
                    UserId = g.Key,
                    Email = user.Email ?? string.Empty,
                    UserName = user.UserName ?? string.Empty,
                    FullName = fullName,
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    LastLoginAt = user.LastLoginAt,
                    Subscriptions = g.Select(ou => new SubscriptionInfoDto
                    {
                        OrganizationUserId = ou.Id,
                        OrganizationId = ou.OrganizationId,
                        OrganizationRole = ou.OrganizationRole.ToString(),
                        LicenseType = ou.LicenseType ?? string.Empty,
                        LicenseAssignmentId = ou.LicenseAssignmentId,
                        SubscriptionOrderId = ou.SubscriptionOrderId,
                        IsActive = ou.IsActive,
                        JoinedAt = ou.JoinedAt,
                        ClassId = ou.ClassId,
                        Bio = ou.Bio,
                        StudentDateOfBirth = ou.StudentDateOfBirth,
                        StudentMajor = ou.StudentMajor,
                        TeacherSpecialization = ou.TeacherSpecialization
                    })
                    .OrderByDescending(s => s.JoinedAt)
                    .ToList()
                };
            })
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Email)
            .ToList();

        return new PagedResult<OrganizationUserGroupedDto>(
            groupedByUser,
            totalUniqueUsers,
            request.PageNumber,
            request.PageSize);
    }
}

