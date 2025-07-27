using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Commands.CreateTeacherProfile;

/// <summary>
/// Handler for CreateTeacherProfileCommand
/// Note: With TPT pattern, this handler updates an existing Teacher entity's profile
/// rather than creating a separate profile entity
/// </summary>
public class CreateTeacherProfileCommandHandler : IRequestHandler<CreateTeacherProfileCommand, Guid>
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateTeacherProfileCommandHandler(
        ITeacherRepository teacherRepository,
        IIdentityUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _teacherRepository = teacherRepository;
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

        // Get teacher from database using new Application repository interface
        var teacher = await _teacherRepository.FindByIdAsync(userGuid);
        if (teacher == null)
            throw new InvalidOperationException("Teacher not found or user is not a teacher");

        // Update teacher profile using TPT entity methods
        teacher.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.Bio,
            request.Specialization
        );

        // Update the teacher entity
        await _teacherRepository.UpdateAsync(teacher);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return teacher.Id;
    }
}
