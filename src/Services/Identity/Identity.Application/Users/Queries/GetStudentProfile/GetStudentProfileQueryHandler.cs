using System.Security.Claims;
using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Queries.GetStudentProfile;

/// <summary>
/// Handler for GetStudentProfileQuery
/// </summary>
public class GetStudentProfileQueryHandler
    : IRequestHandler<GetStudentProfileQuery, GetStudentProfileResponse>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentProfileQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<GetStudentProfileResponse> Handle(
        GetStudentProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get the student using new Application repository interface
        var student = await _studentRepository.FindByIdAsync(request.UserId);

        if (student == null)
            throw new NotFoundException($"Student with ID {request.UserId} not found");

        return new GetStudentProfileResponse
        {
            UserId = student.Id,
            Email = student.Email ?? string.Empty,
            UserName = student.UserName ?? string.Empty,
            FirstName = student.FirstName,
            LastName = student.LastName,
            FullName = student.FullName,
            DateOfBirth = student.DateOfBirth,
            Age = student.GetAge(),
            Bio = student.Bio,
            Major = student.Major,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt,
            LastLoginAt = student.LastLoginAt,
            IsProfileComplete = student.IsProfileComplete(),
            HasMajor = student.HasMajor(),
            IsAdult = student.IsAdult(),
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
