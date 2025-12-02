using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using MediatR;

namespace Identity.Application.Groups.Queries.GetGroupList;

public class GetGroupListQueryHandler : IRequestHandler<GetGroupListQuery, PagedResult<GroupListItemDto>>
{
    private readonly IGroupRepository _groupRepository;
    private readonly IOrganizationUserRepository _organizationUserRepository;

    public GetGroupListQueryHandler(
        IGroupRepository groupRepository,
        IOrganizationUserRepository organizationUserRepository)
    {
        _groupRepository = groupRepository;
        _organizationUserRepository = organizationUserRepository;
    }

    public async Task<PagedResult<GroupListItemDto>> Handle(
        GetGroupListQuery request,
        CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0)
        {
            return new PagedResult<GroupListItemDto>(
                Enumerable.Empty<GroupListItemDto>(),
                0,
                request.PageNumber,
                request.PageSize);
        }

        // Get groups
        var groups = await _groupRepository.GetByOrganizationAsync(
            request.OrganizationId,
            request.IncludeArchived,
            cancellationToken);

        if (!groups.Any())
        {
            return new PagedResult<GroupListItemDto>(
                Enumerable.Empty<GroupListItemDto>(),
                0,
                request.PageNumber,
                request.PageSize);
        }

        // Count students for each group (optimized query)
        var groupIds = groups.Select(g => g.Id).ToList();
        var studentCounts = await _organizationUserRepository.CountStudentsByGroupIdsAsync(
            groupIds,
            activeOnly: true,
            cancellationToken);

        // Map to DTO
        var groupDtos = groups.Select(g => new GroupListItemDto
        {
            Id = g.Id,
            OrganizationId = g.OrganizationId,
            Name = g.Name,
            Description = g.Description,
            Code = g.Code,
            Status = g.Status,
            StudentCount = studentCounts.GetValueOrDefault(g.Id, 0),
            CreatedAt = g.CreatedAt,
            UpdatedAt = g.UpdatedAt
        }).ToList();

        // Apply pagination
        var totalCount = groupDtos.Count;
        var pagedItems = groupDtos
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedResult<GroupListItemDto>(
            pagedItems,
            totalCount,
            request.PageNumber,
            request.PageSize);
    }
}

