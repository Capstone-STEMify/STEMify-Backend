using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using MediatR;

namespace Identity.Application.Users.Commands.DeleteUser;

/// <summary>
/// Handler for DeleteUserCommand using Identity UnitOfWork + Specification Pattern
/// </summary>
public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // Find user by ID
        var userSpec = new UserByIdSpecification(request.UserId);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);

        if (user == null)
            throw new UserNotFoundException(request.UserId);

        // Soft delete: Change status to Inactive instead of hard delete
        user.DeactivateUser();

        // Update user in repository
        await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
