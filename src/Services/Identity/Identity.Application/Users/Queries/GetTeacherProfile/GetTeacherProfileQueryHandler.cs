using System.Security.Claims;
using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Queries.GetTeacherProfile;

/// <summary>
/// Handler for GetTeacherProfileQuery
/// </summary>
public class GetTeacherProfileQueryHandler
    : IRequestHandler<GetTeacherProfileQuery, GetTeacherProfileResponse>
{
    private readonly ITeacherRepository _teacherRepository;

    public GetTeacherProfileQueryHandler(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public async Task<GetTeacherProfileResponse> Handle(
        GetTeacherProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get the teacher using new Application repository interface
        var teacher = await _teacherRepository.FindByIdAsync(request.UserId);

        if (teacher == null)
            throw new NotFoundException($"Teacher with ID {request.UserId} not found");

        return new GetTeacherProfileResponse
        {
            Id = teacher.Id,
            UserId = teacher.Id,
            Email = teacher.Email ?? string.Empty,
            UserName = teacher.UserName ?? string.Empty,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            FullName = teacher.FullName,
            Bio = teacher.Bio,
            Specialization = teacher.Specialization,
            CreatedAt = teacher.CreatedAt,
            UpdatedAt = teacher.UpdatedAt,
            LastLoginAt = teacher.LastLoginAt,
            IsProfileComplete = teacher.IsProfileComplete(),
            HasSpecialization = teacher.HasSpecialization(),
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
