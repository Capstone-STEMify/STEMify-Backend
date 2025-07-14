using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;
using MediatR;

namespace Identity.Application.Users.Commands.CreateUser;

/// <summary>
/// Handler for CreateUserCommand using Identity UnitOfWork + Specification Pattern
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;

    public CreateUserCommandHandler(
        IIdentityUnitOfWork unitOfWork,
        IIdentityService identityService
    )
    {
        _unitOfWork = unitOfWork;
        _identityService = identityService;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Create value objects
        var email = Email.Create(request.Email);
        var userName = UserName.Create(request.UserName);

        // Check uniqueness using Specification Pattern
        var emailSpec = new UserByEmailSpecification(email);
        var existingUserByEmail = await _unitOfWork.Users.FirstOrDefaultAsync(
            emailSpec,
            cancellationToken
        );
        if (existingUserByEmail != null)
            throw new DuplicateUserException("email", request.Email);

        var userNameSpec = new UserByUserNameSpecification(userName);
        var existingUserByUserName = await _unitOfWork.Users.FirstOrDefaultAsync(
            userNameSpec,
            cancellationToken
        );
        if (existingUserByUserName != null)
            throw new DuplicateUserException("userName", request.UserName);

        // Create ASP.NET Identity user with password
        var (result, identityUserId) = await _identityService.CreateUserAsync(
            request.Email,
            request.UserName,
            request.Password
        );
        if (!result)
            throw new InvalidOperationException("Failed to create ASP.NET Identity user");

        // Create domain entity
        var user = request.Role switch
        {
            UserRole.Teacher => User.CreateTeacher(Guid.Parse(identityUserId), email, userName),
            UserRole.Student => User.CreateStudent(Guid.Parse(identityUserId), email, userName),
            UserRole.Admin => User.CreateAdmin(Guid.Parse(identityUserId), email, userName),
            UserRole.Staff => User.CreateStaff(Guid.Parse(identityUserId), email, userName),
            _ => throw new ArgumentException($"Invalid role: {request.Role}"),
        };

        // Save to database
        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
