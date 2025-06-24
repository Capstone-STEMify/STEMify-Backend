using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Identity.Application.Users.Queries.GetTeacherProfile;

/// <summary>
/// Handler for GetTeacherProfileQuery
/// </summary>
public class GetTeacherProfileQueryHandler
    : IRequestHandler<GetTeacherProfileQuery, GetTeacherProfileResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetTeacherProfileQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetTeacherProfileResponse> Handle(
        GetTeacherProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        var userSpec = new UserByIdWithTeacherProfileSpecification(request.UserId);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);

        if (user == null)
            throw new InvalidOperationException("User not found");

        if (user.Role != UserRole.Teacher)
            throw new InvalidOperationException("User is not a teacher");

        if (user.TeacherProfile == null)
            throw new InvalidOperationException("Teacher profile not found");

        return new GetTeacherProfileResponse
        {
            UserId = user.Id,
            Email = user.Email.Value,
            UserName = user.UserName.Value,
            FirstName = user.TeacherProfile.FirstName,
            LastName = user.TeacherProfile.LastName,
            FullName = user.TeacherProfile.FullName,
            Bio = user.TeacherProfile.Bio,
            Specialization = user.TeacherProfile.Specialization,
            CreatedAt = user.TeacherProfile.CreatedAt,
            UpdatedAt = user.TeacherProfile.UpdatedAt,
            LastLoginAt = user.LastLoginAt,
            IsProfileComplete = user.TeacherProfile.IsProfileComplete(),
            HasSpecialization = user.TeacherProfile.HasSpecialization(),
        };
    }
}

/// <summary>
/// Handler for GetMyTeacherProfileQuery
/// </summary>
public class GetMyTeacherProfileQueryHandler
    : IRequestHandler<GetMyTeacherProfileQuery, GetTeacherProfileResponse>
{
    private readonly IMediator _mediator;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetMyTeacherProfileQueryHandler(
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _mediator = mediator;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<GetTeacherProfileResponse> Handle(
        GetMyTeacherProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = _httpContextAccessor
            .HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            throw new UnauthorizedAccessException("User not authenticated");

        var query = new GetTeacherProfileQuery { UserId = userGuid };
        return await _mediator.Send(query, cancellationToken);
    }
}
