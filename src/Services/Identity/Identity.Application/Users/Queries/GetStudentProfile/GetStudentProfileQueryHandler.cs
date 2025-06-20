using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Queries.GetStudentProfile;

/// <summary>
/// Handler for GetStudentProfileQuery
/// </summary>
public class GetStudentProfileQueryHandler
    : IRequestHandler<GetStudentProfileQuery, GetStudentProfileResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetStudentProfileQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetStudentProfileResponse> Handle(
        GetStudentProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        var userSpec = new UserByIdWithStudentProfileSpecification(request.UserId);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);

        if (user == null)
            throw new InvalidOperationException("User not found");

        if (user.Role != UserRole.Student)
            throw new InvalidOperationException("User is not a student");

        if (user.StudentProfile == null)
            throw new InvalidOperationException("Student profile not found");

        return new GetStudentProfileResponse
        {
            UserId = user.Id,
            Email = user.Email.Value,
            UserName = user.UserName.Value,
            FirstName = user.StudentProfile.FirstName,
            LastName = user.StudentProfile.LastName,
            FullName = user.StudentProfile.FullName,
            DateOfBirth = user.StudentProfile.DateOfBirth,
            Age = user.StudentProfile.GetAge(),
            Bio = user.StudentProfile.Bio,
            Major = user.StudentProfile.Major,
            CreatedAt = user.StudentProfile.CreatedAt,
            UpdatedAt = user.StudentProfile.UpdatedAt,
            LastLoginAt = user.LastLoginAt,
            IsProfileComplete = user.StudentProfile.IsProfileComplete(),
            HasMajor = user.StudentProfile.HasMajor(),
            IsAdult = user.StudentProfile.IsAdult(),
        };
    }
}

/// <summary>
/// Handler for GetMyStudentProfileQuery
/// </summary>
public class GetMyStudentProfileQueryHandler
    : IRequestHandler<GetMyStudentProfileQuery, GetStudentProfileResponse>
{
    private readonly IMediator _mediator;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetMyStudentProfileQueryHandler(
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _mediator = mediator;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<GetStudentProfileResponse> Handle(
        GetMyStudentProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = _httpContextAccessor
            .HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            throw new UnauthorizedAccessException("User not authenticated");

        var query = new GetStudentProfileQuery { UserId = userGuid };
        return await _mediator.Send(query, cancellationToken);
    }
}
