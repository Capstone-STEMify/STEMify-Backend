using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Identity.Application.Users.Commands.UpdateStudentProfile;

/// <summary>
/// Handler for UpdateStudentProfileCommand
/// </summary>
public class UpdateStudentProfileCommandHandler : IRequestHandler<UpdateStudentProfileCommand>
{
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateStudentProfileCommandHandler(
        IIdentityUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task Handle(
        UpdateStudentProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get current user ID from claims
        var userId = _httpContextAccessor
            .HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            throw new UnauthorizedAccessException("User not authenticated");

        // Get user from database with student profile
        var userSpec = new UserByIdWithStudentProfileSpecification(userGuid);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);
        if (user == null)
            throw new InvalidOperationException("User not found");

        // Verify user is a student
        if (user.Role != UserRole.Student)
            throw new InvalidOperationException("Only students can update student profiles");

        // Check if student profile exists
        if (user.StudentProfile == null)
            throw new InvalidOperationException(
                "Student profile does not exist. Create profile first."
            );

        // Update profile
        user.StudentProfile.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Bio,
            request.Major
        );

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
