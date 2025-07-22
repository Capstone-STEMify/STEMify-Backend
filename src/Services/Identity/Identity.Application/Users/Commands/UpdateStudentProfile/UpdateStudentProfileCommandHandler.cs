using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateStudentProfile;

/// <summary>
/// Handler for UpdateStudentProfileCommand
/// Updated for TPT pattern - works directly with Student entity
/// </summary>
public class UpdateStudentProfileCommandHandler : IRequestHandler<UpdateStudentProfileCommand>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateStudentProfileCommandHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UpdateStudentProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get student from database using TPT-aware repository
        var student = await _unitOfWork.Users.GetStudentAsync(request.UserId);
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
        await _unitOfWork.Users.UpdateAsync(student);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
