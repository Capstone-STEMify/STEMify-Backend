using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateTeacherProfile;

/// <summary>
/// Handler for UpdateTeacherProfileCommand
/// Updated for TPT pattern - works directly with Teacher entity
/// </summary>
public class UpdateTeacherProfileCommandHandler : IRequestHandler<UpdateTeacherProfileCommand>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateTeacherProfileCommandHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UpdateTeacherProfileCommand request,
        CancellationToken cancellationToken
    )
    {
        // Get teacher from database using TPT-aware repository
        var teacher = await _unitOfWork.Users.GetTeacherAsync(request.UserId);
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
        await _unitOfWork.Users.UpdateAsync(teacher);

        // Save changes to persist domain events
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
