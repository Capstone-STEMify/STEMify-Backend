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

        var licenseProjections = await _licenseReadRepository.GetByOrganizationIdAsync(
            request.OrganizationId,
            cancellationToken);

        var (allUserIds, _) = await _organizationUserRepository.GetDistinctUserIdsByOrganizationAsync(
            request.OrganizationId,
            request.ActiveOnly,
            pageNumber: 1,
            pageSize: int.MaxValue, // Get all user IDs without pagination
            cancellationToken);

        if (allUserIds.Count == 0)
        {
            return new PagedResult<OrganizationUserGroupedDto>(
                Enumerable.Empty<OrganizationUserGroupedDto>(),
                0,
                request.PageNumber,
                request.PageSize);
        }

        var organizationUsers = await _organizationUserRepository.GetSubscriptionsForUsersAsync(
            request.OrganizationId,
            allUserIds,
            request.ActiveOnly,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            organizationUsers = organizationUsers
                .Where(ou => ou.User != null && (
                    (ou.User.Email != null && ou.User.Email.ToLower().Contains(searchTerm)) ||
                    (ou.User.UserName != null && ou.User.UserName.ToLower().Contains(searchTerm)) ||
                    (ou.User.FullName != null && ou.User.FullName.ToLower().Contains(searchTerm)) ||
                    (ou.User.FirstName != null && ou.User.FirstName.ToLower().Contains(searchTerm)) ||
                    (ou.User.LastName != null && ou.User.LastName.ToLower().Contains(searchTerm))
                ))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            if (Enum.TryParse<OrganizationRole>(request.Role, ignoreCase: true, out var roleFilter))
            {
                organizationUsers = organizationUsers
                    .Where(ou => ou.OrganizationRole == roleFilter)
                    .ToList();
            }
        }

        if (request.GroupId.HasValue)
        {
            if (request.GroupId.Value > 0)
            {
                organizationUsers = organizationUsers
                    .Where(ou => ou.GroupId == request.GroupId.Value)
                    .ToList();
            }
            else if (request.GroupId.Value == 0)
            {
                organizationUsers = organizationUsers
                    .Where(ou => !ou.GroupId.HasValue)
                    .ToList();
            }
        }

                if (!string.IsNullOrWhiteSpace(request.Status))
        {
            if (Enum.TryParse<LicenseAssignmentStatus>(request.Status, ignoreCase: true, out var statusFilter))
            {
                licenseProjections = licenseProjections
                    .Where(l => l.Status == statusFilter)
                    .ToList();
                
                var matchingOrgUserIds = licenseProjections
                    .Select(l => l.OrganizationUserId)
                    .Distinct()
                    .ToHashSet();
                
                organizationUsers = organizationUsers
                    .Where(ou => matchingOrgUserIds.Contains(ou.Id))
                    .ToList();
            }
        }

       if (!string.IsNullOrWhiteSpace(request.SubscriptionOrderId))
        {
            if (int.TryParse(request.SubscriptionOrderId, out var subscriptionOrderId))
            {
                licenseProjections = licenseProjections
                    .Where(l => l.SubscriptionOrderId == subscriptionOrderId)
                    .ToList();
                
                var matchingOrgUserIds = licenseProjections
                    .Select(l => l.OrganizationUserId)
                    .Distinct()
                    .ToHashSet();
                
                organizationUsers = organizationUsers
                    .Where(ou => matchingOrgUserIds.Contains(ou.Id))
                    .ToList();
            }
        }

        var licensesByOrgUserId = licenseProjections
            .GroupBy(p => p.OrganizationUserId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var allGroupedByUser = organizationUsers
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
                    Subscriptions = g.SelectMany(ou =>
                    {
                        if (!licensesByOrgUserId.TryGetValue(ou.Id, out var licenses) || licenses.Count == 0)
                        {
                            return new[]
                            {
                                new SubscriptionInfoDto
                                {
                                    OrganizationUserId = ou.Id,
                                    OrganizationId = ou.OrganizationId,
                                    OrganizationRole = ou.OrganizationRole.ToString(),
                                    LicenseType = ou.OrganizationRole.ToString(),
                                    LicenseAssignmentId = null,
                                    SubscriptionOrderId = null,
                                    IsActive = false,
                                    JoinedAt = ou.JoinedAt,
                                    GroupName = ou.Group?.Name,
                                    GroupCode = ou.Group?.Code,
                                    Bio = ou.Bio,
                                    StudentDateOfBirth = ou.StudentDateOfBirth,
                                    StudentMajor = ou.StudentMajor,
                                    TeacherSpecialization = ou.TeacherSpecialization
                                }
                            };
                        }

                        return licenses.Select(license => new SubscriptionInfoDto
                        {
                            OrganizationUserId = ou.Id,
                            OrganizationId = ou.OrganizationId,
                            OrganizationRole = ou.OrganizationRole.ToString(),
                            LicenseType = license.LicenseType,
                            LicenseAssignmentId = license.LicenseAssignmentId.ToString(),
                            SubscriptionOrderId = license.SubscriptionOrderId,
                            IsActive = license.Status == LicenseAssignmentStatus.Active,
                            JoinedAt = ou.JoinedAt,
                            GroupName = ou.Group?.Name,
                            GroupCode = ou.Group?.Code,
                            Bio = ou.Bio,
                            StudentDateOfBirth = ou.StudentDateOfBirth,
                            StudentMajor = ou.StudentMajor,
                            TeacherSpecialization = ou.TeacherSpecialization
                        });
                    })
                    .OrderByDescending(s => s.JoinedAt)
                    .ThenByDescending(s => s.IsActive)
                    .ToList()
                };
            })
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Email)
            .ToList();

        var totalUniqueUsers = allGroupedByUser.Count;

       var paginatedResults = allGroupedByUser
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedResult<OrganizationUserGroupedDto>(
            paginatedResults,
            totalUniqueUsers,
            request.PageNumber,
            request.PageSize);
    }

}

