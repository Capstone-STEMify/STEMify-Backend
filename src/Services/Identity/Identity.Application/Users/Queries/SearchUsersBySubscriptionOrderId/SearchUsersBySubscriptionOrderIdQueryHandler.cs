using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.SearchUsersBySubscriptionOrderId;

public class SearchUsersBySubscriptionOrderIdQueryHandler
    : IRequestHandler<SearchUsersBySubscriptionOrderIdQuery, PagedResult<UserSummaryDto>>
{
    private readonly IOrganizationUserRepository _organizationUserRepository;

    public SearchUsersBySubscriptionOrderIdQueryHandler(IOrganizationUserRepository organizationUserRepository)
    {
        _organizationUserRepository = organizationUserRepository;
    }

    public async Task<PagedResult<UserSummaryDto>> Handle(
        SearchUsersBySubscriptionOrderIdQuery request,
        CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _organizationUserRepository
            .SearchBySubscriptionOrderIdAsync(request.SubscriptionOrderId, request.PageNumber, request.PageSize, cancellationToken);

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

        return new PagedResult<UserSummaryDto>(userSummaries, totalCount, request.PageNumber, request.PageSize);
    }
}


