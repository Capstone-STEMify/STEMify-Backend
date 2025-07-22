using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateTeacherSpecialization;

/// <summary>
/// Handler for UpdateTeacherSpecializationCommand
/// </summary>
public class UpdateTeacherSpecializationCommandHandler(
    IIdentityUnitOfWork unitOfWork
) : IRequestHandler<UpdateTeacherSpecializationCommand>
{
    public async Task Handle(
        UpdateTeacherSpecializationCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get teacher from database using TPT-aware repository
        var teacher = await unitOfWork.Users.GetTeacherAsync(request.UserId);
        if (teacher == null)
            throw new InvalidOperationException("Teacher not found or user is not a teacher");

        // Update specialization using domain method
        teacher.UpdateSpecialization(request.Specialization);

        // Update the teacher entity
        await unitOfWork.Users.UpdateAsync(teacher);

        // Save changes to persist domain events
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}