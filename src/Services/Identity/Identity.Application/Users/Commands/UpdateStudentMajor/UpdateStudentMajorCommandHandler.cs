using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateStudentMajor;

/// <summary>
/// Handler for UpdateStudentMajorCommand
/// Works with TPT Student entity to update major field using IStudentRepository
/// </summary>
public class UpdateStudentMajorCommandHandler : IRequestHandler<UpdateStudentMajorCommand>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateStudentMajorCommandHandler(
        IStudentRepository studentRepository,
        IIdentityUnitOfWork unitOfWork
    )
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateStudentMajorCommand request, CancellationToken cancellationToken)
    {
        // Get student from database using new Application repository interface
        var student = await _studentRepository.FindByIdAsync(request.UserId, cancellationToken);
        if (student == null)
            throw new NotFoundException("Student", request.UserId);

        // Update student's major using domain method
        student.UpdateMajor(request.Major);

        // Update the student entity using the repository
        await _studentRepository.UpdateAsync(student, cancellationToken);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
