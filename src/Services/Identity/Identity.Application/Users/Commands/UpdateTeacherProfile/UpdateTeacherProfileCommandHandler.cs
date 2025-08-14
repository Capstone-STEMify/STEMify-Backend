using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateTeacherProfile;

/// <summary>
/// Handler for UpdateTeacherProfileCommand
/// Updated for TPT pattern - works directly with Teacher entity using ITeacherRepository
/// </summary>
public class UpdateTeacherProfileCommandHandler : IRequestHandler<UpdateTeacherProfileCommand>
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateTeacherProfileCommandHandler(
        ITeacherRepository teacherRepository,
        IIdentityUnitOfWork unitOfWork
    )
    {
        _teacherRepository = teacherRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UpdateTeacherProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get teacher from database using new Application repository interface
        var teacher = await _teacherRepository.FindByIdAsync(request.UserId, cancellationToken);
        if (teacher == null)
            throw new NotFoundException("Teacher", request.UserId);

        // Update teacher profile using TPT entity methods
        teacher.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.Bio,
            request.Specialization
        );

        // Update the teacher entity using the repository
        await _teacherRepository.UpdateAsync(teacher, cancellationToken);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
