using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.SearchUsers;

public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, PagedResult<UserSummaryDto>>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;

    public SearchUsersQueryHandler(IOrganizationUserRepository organizationUserRepository)
    {
        _organizationUserRepository = organizationUserRepository;
    }

    public async Task<PagedResult<UserSummaryDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var page = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var size = request.PageSize <= 0 ? 20 : request.PageSize;

        var (items, totalCount) = await _organizationUserRepository.SearchAsync(
            request.SubscriptionOrderId,
            request.LicenseType,
            request.Search,
            request.OrderBy,
            request.Status,
            request.Role,
            page,
            size,
            cancellationToken);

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


