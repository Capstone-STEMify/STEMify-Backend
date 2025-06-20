using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Commands.CreateStudentProfile;

/// <summary>
/// Handler for CreateStudentProfileCommand
/// </summary>
public class CreateStudentProfileCommandHandler : IRequestHandler<CreateStudentProfileCommand, Guid>
{
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateStudentProfileCommandHandler(
        IIdentityUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Guid> Handle(
        CreateStudentProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get current user ID from claims
        var userId = _httpContextAccessor
            .HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            throw new UnauthorizedAccessException("User not authenticated");

        // Get user from database
        var userSpec = new UserByIdSpecification(userGuid);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);
        if (user == null)
            throw new InvalidOperationException("User not found");

        // Verify user is a student
        if (user.Role != UserRole.Student)
            throw new InvalidOperationException("Only students can create student profiles");

        // Check if student profile already exists
        if (user.StudentProfile != null)
            throw new InvalidOperationException("Student profile already exists");

        // Create student profile
        user.CreateStudentProfile(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Bio,
            request.Major
        );

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
