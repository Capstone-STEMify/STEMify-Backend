using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using MediatR;

namespace Identity.Application.Users.Queries.GetActiveUsersQuery;

public class GetActiveUsersQuery : IRequest<IEnumerable<ActiveUserDto>> { }

public class ActiveUserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

/// <summary>
/// Handler for GetActiveUsersQuery using Identity UnitOfWork
/// </summary>
public class GetActiveUsersQueryHandler
    : IRequestHandler<GetActiveUsersQuery, IEnumerable<ActiveUserDto>>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetActiveUsersQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ActiveUserDto>> Handle(
        GetActiveUsersQuery request,
        CancellationToken cancellationToken
    )
    {
        // Using Specification Pattern with Ardalis
        var spec = new ActiveUsersSpecification();
        var activeUsers = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

        return activeUsers.Select(user => new ActiveUserDto
        {
            Id = user.Id,
            Email = user.Email.Value,
            UserName = user.UserName.Value,
            Role = user.Role.ToString(),
        });
    }
}
