using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Commands.CreateTeacherProfile;

/// <summary>
/// Handler for CreateTeacherProfileCommand
/// </summary>
public class CreateTeacherProfileCommandHandler : IRequestHandler<CreateTeacherProfileCommand, Guid>
{
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateTeacherProfileCommandHandler(
        IIdentityUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Guid> Handle(
        CreateTeacherProfileCommand request,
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

        // Verify user is a teacher
        if (user.Role != UserRole.Teacher)
            throw new InvalidOperationException("Only teachers can create teacher profiles");

        // Check if teacher profile already exists
        if (user.TeacherProfile != null)
            throw new InvalidOperationException("Teacher profile already exists");

        // Create teacher profile
        user.CreateTeacherProfile(
            request.FirstName,
            request.LastName,
            request.Bio,
            request.Specialization
        );

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
