using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using Identity.Domain.Entities;
using MediatR;

namespace Identity.Application.Users.Queries.SearchUsers;

public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, PagedResult<UserSummaryDto>>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly IOrganizationUserLicenseReadRepository _licenseReadRepository;

    public SearchUsersQueryHandler(
        IOrganizationUserRepository organizationUserRepository,
        IOrganizationUserLicenseReadRepository licenseReadRepository)
    {
        _organizationUserRepository = organizationUserRepository;
        _licenseReadRepository = licenseReadRepository;
    }

    public async Task<PagedResult<UserSummaryDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var page = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var size = request.PageSize <= 0 ? 20 : request.PageSize;

        var baseQuery = await _organizationUserRepository.GetByOrganizationAsync(
            request.OrganizationId,
            activeOnly: true,
            pageNumber: page,
            pageSize: size,
            cancellationToken);

        // Optional filters by license/subscription are now applied via read model
        IEnumerable<OrganizationUser> filtered = baseQuery;

        if (request.SubscriptionOrderId.HasValue || !string.IsNullOrWhiteSpace(request.LicenseType))
        {
            var licenseProjections = await _licenseReadRepository.GetByOrganizationIdAsync(
                request.OrganizationId,
                cancellationToken);

            var orgUserIds = licenseProjections
                .Where(p =>
                    (!request.SubscriptionOrderId.HasValue ||
                     p.ActiveStudentSubscriptionOrderId == request.SubscriptionOrderId ||
                     p.ActiveTeacherSubscriptionOrderId == request.SubscriptionOrderId ||
                     p.ActiveAdminSubscriptionOrderId == request.SubscriptionOrderId) &&
                    (string.IsNullOrWhiteSpace(request.LicenseType) ||
                     (string.Equals(request.LicenseType, "Student", StringComparison.OrdinalIgnoreCase) && p.HasActiveStudentLicense) ||
                     (string.Equals(request.LicenseType, "Teacher", StringComparison.OrdinalIgnoreCase) && p.HasActiveTeacherLicense) ||
                     (string.Equals(request.LicenseType, "OrganizationAdmin", StringComparison.OrdinalIgnoreCase) && p.HasActiveAdminLicense)))
                .Select(p => p.Id)
                .Distinct()
                .ToHashSet();

            filtered = filtered.Where(ou => orgUserIds.Contains(ou.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLower();
            filtered = filtered.Where(ou =>
                (ou.User.Email != null && ou.User.Email.ToLower().Contains(term)) ||
                (ou.User.UserName != null && ou.User.UserName.ToLower().Contains(term)) ||
                (ou.User.FullName != null && ou.User.FullName.ToLower().Contains(term)) ||
                (ou.User.FirstName != null && ou.User.FirstName.ToLower().Contains(term)) ||
                (ou.User.LastName != null && ou.User.LastName.ToLower().Contains(term)));
        }

        var items = filtered.ToList();
        var totalCount = items.Count;

        var userSummaries = items.Select(ou => new UserSummaryDto
        {
            Id = ou.User.Id,
            Email = ou.User.Email ?? string.Empty,
            UserName = ou.User.UserName ?? string.Empty,
            FullName = ou.User.FullName ?? string.Empty,
            FirstName = ou.User.FirstName ?? string.Empty,
            LastName = ou.User.LastName ?? string.Empty,
            UserType = ou.User.Role.ToString(),
            Status = ou.User.Status.ToString(),
            CreatedAt = ou.User.CreatedAt,
            LastLoginAt = ou.User.LastLoginAt,
        });

        return new PagedResult<UserSummaryDto>(userSummaries, totalCount, page, size);
    }
}


