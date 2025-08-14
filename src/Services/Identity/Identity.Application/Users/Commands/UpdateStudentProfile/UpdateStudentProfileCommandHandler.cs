using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateStudentProfile;

/// <summary>
/// Handler for UpdateStudentProfileCommand
/// Updated for TPT pattern - works directly with Student entity using IStudentRepository
/// </summary>
public class UpdateStudentProfileCommandHandler : IRequestHandler<UpdateStudentProfileCommand>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateStudentProfileCommandHandler(
        IStudentRepository studentRepository,
        IIdentityUnitOfWork unitOfWork
    )
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UpdateStudentProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get student from database using new Application repository interface
        var student = await _studentRepository.FindByIdAsync(request.UserId, cancellationToken);
        if (student == null)
            throw new NotFoundException("Student", request.UserId);

        // Update student profile using TPT entity methods
        student.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.Bio,
            request.Major
        );

        // Update the student entity using the repository
        await _studentRepository.UpdateAsync(student, cancellationToken);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
