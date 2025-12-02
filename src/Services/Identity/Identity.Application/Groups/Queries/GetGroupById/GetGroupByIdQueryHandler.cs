using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Groups.Dtos;
using Identity.Domain.Enums;
using MediatR;

namespace Identity.Application.Groups.Queries.GetGroupById;

public class GetGroupByIdQueryHandler : IRequestHandler<GetGroupByIdQuery, GroupDetailDto>
{
    private readonly IGroupRepository _groupRepository;
    private readonly IOrganizationUserRepository _organizationUserRepository;

    public GetGroupByIdQueryHandler(
        IGroupRepository groupRepository,
        IOrganizationUserRepository organizationUserRepository)
    {
        _groupRepository = groupRepository;
        _organizationUserRepository = organizationUserRepository;
    }

    public async Task<GroupDetailDto> Handle(
        GetGroupByIdQuery request,
        CancellationToken cancellationToken)
    {
        var group = await _groupRepository.FindByIdAsync(request.GroupId, cancellationToken);
        if (group == null)
            throw new NotFoundException($"Group with ID {request.GroupId} not found");
        var students = await _organizationUserRepository.GetStudentsByGroupIdAsync(
            request.GroupId,
            activeOnly: request.ActiveOnly,
            cancellationToken);

        var studentDtos = students
            .Where(ou => ou.OrganizationRole == OrganizationRole.Student && (!request.ActiveOnly || ou.IsActive == request.ActiveOnly))
            .Select(ou => new GroupStudentDto
            {
                OrganizationUserId = ou.Id,
                UserId = ou.UserId,
                Email = ou.User.Email ?? string.Empty,
                UserName = ou.User.UserName ?? string.Empty,
                FullName = ou.User.FullName ?? string.Empty,
                SubscriptionOrderId = ou.SubscriptionOrderId,
                JoinedAt = ou.JoinedAt,
                IsActive = ou.IsActive
            })
            .OrderBy(s => s.FullName)
            .ThenBy(s => s.Email)
            .ToList();

        return new GroupDetailDto
        {
            Id = group.Id,
            OrganizationId = group.OrganizationId,
            Name = group.Name,
            Description = group.Description,
            Code = group.Code,
            Status = group.Status,
            CreatedByUserId = group.CreatedByUserId,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Students = studentDtos
        };
    }
}

