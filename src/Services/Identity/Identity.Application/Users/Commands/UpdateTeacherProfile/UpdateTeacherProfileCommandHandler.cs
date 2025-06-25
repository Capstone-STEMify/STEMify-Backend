using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Commands.UpdateTeacherProfile;

/// <summary>
/// Handler for UpdateTeacherProfileCommand
/// </summary>
public class UpdateTeacherProfileCommandHandler : IRequestHandler<UpdateTeacherProfileCommand>
{
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateTeacherProfileCommandHandler(
        IIdentityUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task Handle(
        UpdateTeacherProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get current user ID from claims
        var userId = _httpContextAccessor
            .HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)
            ?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            throw new UnauthorizedAccessException("User not authenticated");

        // Get user from database with teacher profile
        var userSpec = new UserByIdWithTeacherProfileSpecification(userGuid);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);
        if (user == null)
            throw new InvalidOperationException("User not found");

        // Verify user is a teacher
        if (user.Role != UserRole.Teacher)
            throw new InvalidOperationException("Only teachers can update teacher profiles");

        // Check if teacher profile exists
        if (user.TeacherProfile == null)
            throw new InvalidOperationException(
                "Teacher profile does not exist. Create profile first."
            );

        // Update profile
        user.TeacherProfile.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.Bio,
            request.Specialization
        );

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
