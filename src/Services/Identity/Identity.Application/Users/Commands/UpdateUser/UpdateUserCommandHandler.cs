using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.ValueObjects;
using MediatR;

namespace Identity.Application.Users.Commands.UpdateUser;

/// <summary>
/// Handler for UpdateUserCommand using Identity UnitOfWork + Specification Pattern
/// </summary>
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Find user by ID
        var userSpec = new UserByIdSpecification(request.UserId);
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(userSpec, cancellationToken);

        if (user == null)
            throw new UserNotFoundException(request.UserId);

        // Update email if provided
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var newEmail = Email.Create(request.Email);

            // Check if email is already taken by another user
            var emailSpec = new UserByEmailSpecification(newEmail);
            var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(
                emailSpec,
                cancellationToken
            );

            if (existingUser != null && existingUser.Id != request.UserId)
                throw new DuplicateUserException("email", request.Email);

            user.UpdateEmail(newEmail);
        }

        // Update username if provided
        if (!string.IsNullOrWhiteSpace(request.UserName))
        {
            var newUserName = UserName.Create(request.UserName);

            // Check if username is already taken by another user
            var userNameSpec = new UserByUserNameSpecification(newUserName);
            var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(
                userNameSpec,
                cancellationToken
            );

            if (existingUser != null && existingUser.Id != request.UserId)
                throw new DuplicateUserException("userName", request.UserName);

            user.UpdateUserName(newUserName);
        }

        // Update user in repository
        await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
