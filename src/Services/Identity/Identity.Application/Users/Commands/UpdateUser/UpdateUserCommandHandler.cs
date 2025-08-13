using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.Application.Users.Commands.UpdateUser;

/// <summary>
/// Handler for UpdateUserCommand using TPT pattern with UserManager
/// </summary>
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public UpdateUserCommandHandler(
        IUserRepository userRepository,
        IIdentityUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager
    )
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Find user by ID
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
            throw new UserNotFoundException(request.UserId);

        var updateRequired = false;

        // Update email if provided
        if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
        {
            // Check if email is already taken by another user
            if (!await _userRepository.IsEmailUniqueAsync(request.Email, request.UserId))
                throw new DuplicateUserException("email", request.Email);

            var result = await _userManager.SetEmailAsync(user, request.Email);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to update email: {errors}");
            }
            updateRequired = true;
        }

        // Update username if provided
        if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.UserName)
        {
            // Check if username is already taken by another user
            if (!await _userRepository.IsUserNameUniqueAsync(request.UserName, request.UserId))
                throw new DuplicateUserException("userName", request.UserName);

            var result = await _userManager.SetUserNameAsync(user, request.UserName);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to update username: {errors}");
            }
            updateRequired = true;
        }

        if (updateRequired)
        {
            // Update the user entity to trigger UpdatedAt timestamp
            user.UpdateTimestamp();

            // Update user in repository
            await _userRepository.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return true;
    }
}
