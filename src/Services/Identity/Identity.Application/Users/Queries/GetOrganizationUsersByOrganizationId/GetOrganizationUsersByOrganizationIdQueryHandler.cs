using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using Identity.Application.ReadModels;
using Identity.Domain.Enums;
using MediatR;
using Shared.Enums;

namespace Identity.Application.Users.Queries.GetOrganizationUsersByOrganizationId;

public class GetOrganizationUsersByOrganizationIdQueryHandler
    : IRequestHandler<GetOrganizationUsersByOrganizationIdQuery, PagedResult<OrganizationUserGroupedDto>>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IOrganizationUserLicenseReadRepository _licenseReadRepository;

    public GetOrganizationUsersByOrganizationIdQueryHandler(
        IOrganizationUserRepository organizationUserRepository,
        IOrganizationUserLicenseReadRepository licenseReadRepository)
    {
        _organizationUserRepository = organizationUserRepository;
        _licenseReadRepository = licenseReadRepository;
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

        
        var licenseProjections = await _licenseReadRepository.GetByOrganizationIdAsync(
            request.OrganizationId,
            cancellationToken);


        var licensesByOrgUserId = licenseProjections
            .GroupBy(p => p.OrganizationUserId)
            .ToDictionary(g => g.Key, g => g.ToList());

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
                    Subscriptions = g.Select(ou => 
                    {
                        // Find matching active license for this OrganizationUser and role
                        var matchingLicense = licensesByOrgUserId.TryGetValue(ou.Id, out var licenses)
                            ? licenses.FirstOrDefault(l => 
                                l.Status == LicenseAssignmentStatus.Active && 
                                l.LicenseType.Equals(ou.OrganizationRole.ToString(), StringComparison.OrdinalIgnoreCase))
                            : null;

                        var isActive = matchingLicense?.Status == LicenseAssignmentStatus.Active;

                        return new SubscriptionInfoDto
                        {
                            OrganizationUserId = ou.Id,
                            OrganizationId = ou.OrganizationId,
                            OrganizationRole = ou.OrganizationRole.ToString(),
                            LicenseType = ou.OrganizationRole.ToString(),
                            LicenseAssignmentId = matchingLicense?.LicenseAssignmentId.ToString(),
                            SubscriptionOrderId = matchingLicense?.SubscriptionOrderId,
                            IsActive = isActive,
                            JoinedAt = ou.JoinedAt,
                            ClassId = ou.ClassId,
                            Bio = ou.Bio,
                            StudentDateOfBirth = ou.StudentDateOfBirth,
                            StudentMajor = ou.StudentMajor,
                            TeacherSpecialization = ou.TeacherSpecialization
                        };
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

