using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Identity.Application.Users.Commands.CreateStudentProfile;

/// <summary>
/// Handler for CreateStudentProfileCommand
/// Note: With TPT pattern, this handler updates an existing Student entity's profile
/// rather than creating a separate profile entity
/// </summary>
public class CreateStudentProfileCommandHandler : IRequestHandler<CreateStudentProfileCommand, Guid>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateStudentProfileCommandHandler(
        IStudentRepository studentRepository,
        IIdentityUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _studentRepository = studentRepository;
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

        // Get student from database using new Application repository interface
        var student = await _studentRepository.FindByIdAsync(userGuid);
        if (student == null)
            throw new InvalidOperationException("Student not found or user is not a student");

        // Update student profile using TPT entity methods
        student.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Bio,
            request.Major
        );

        // Update the student entity
        await _studentRepository.UpdateAsync(student);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return student.Id;
    }
}
