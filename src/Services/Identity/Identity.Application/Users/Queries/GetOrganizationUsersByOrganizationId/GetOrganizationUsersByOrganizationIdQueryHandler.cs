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

        // Get all organization users (we need all to group properly)
        // For better performance with large datasets, we could optimize this later
        var allOrganizationUsers = await _organizationUserRepository.GetByOrganizationAsync(
            request.OrganizationId,
            request.ActiveOnly,
            pageNumber: 1,
            pageSize: int.MaxValue, // Get all to group properly
            cancellationToken);

        // Get total unique user count for pagination
        var uniqueUserIds = allOrganizationUsers
            .Where(ou => ou.User != null)
            .Select(ou => ou.UserId)
            .Distinct()
            .ToList();

        var totalUniqueUsers = uniqueUserIds.Count;

        // Group by UserId
        var groupedByUser = allOrganizationUsers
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
                    .OrderByDescending(s => s.JoinedAt) // Most recent subscription first
                    .ToList()
                };
            })
            .OrderBy(u => u.FullName) // Sort by name
            .ThenBy(u => u.Email)
            .ToList();

        // Apply pagination on grouped users
        var paginatedUsers = groupedByUser
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedResult<OrganizationUserGroupedDto>(
            paginatedUsers,
            totalUniqueUsers,
            request.PageNumber,
            request.PageSize);
    }
}

