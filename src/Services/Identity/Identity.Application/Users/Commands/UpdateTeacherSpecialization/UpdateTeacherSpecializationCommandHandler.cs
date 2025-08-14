using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateTeacherSpecialization;

/// <summary>
/// Handler for UpdateTeacherSpecializationCommand
/// </summary>
public class UpdateTeacherSpecializationCommandHandler
    : IRequestHandler<UpdateTeacherSpecializationCommand>
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateTeacherSpecializationCommandHandler(
        ITeacherRepository teacherRepository,
        IIdentityUnitOfWork unitOfWork
    )
    {
        _teacherRepository = teacherRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UpdateTeacherSpecializationCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get teacher from database using new Application repository interface
        var teacher = await _teacherRepository.FindByIdAsync(request.UserId, cancellationToken);
        if (teacher == null)
            throw new InvalidOperationException("Teacher not found or user is not a teacher");

        // Update specialization using domain method
        teacher.UpdateSpecialization(request.Specialization);

        // Update the teacher entity
        await _teacherRepository.UpdateAsync(teacher, cancellationToken);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
