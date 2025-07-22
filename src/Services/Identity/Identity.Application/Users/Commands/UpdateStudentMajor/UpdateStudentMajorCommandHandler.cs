using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateStudentMajor;

/// <summary>
/// Handler for UpdateStudentMajorCommand
/// Works with TPT Student entity to update major field
/// </summary>
public class UpdateStudentMajorCommandHandler : IRequestHandler<UpdateStudentMajorCommand>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateStudentMajorCommandHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateStudentMajorCommand request, CancellationToken cancellationToken)
    {
        // Get student from database using TPT-aware repository
        var student = await _unitOfWork.Users.GetStudentAsync(request.UserId);
        if (student == null)
            throw new NotFoundException($"Student with ID {request.UserId} not found");

        // Update student's major using domain method
        student.UpdateMajor(request.Major);

        // Update the student entity
        await _unitOfWork.Users.UpdateAsync(student);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}