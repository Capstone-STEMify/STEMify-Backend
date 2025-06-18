using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Identity;

namespace Identity.Infrastructure.Extensions;

public static class ApplicationUserExtensions
{
    /// <summary>
    /// Convert ApplicationUser to Domain User entity
    /// </summary>
    public static User ToDomainUser(this ApplicationUser applicationUser)
    {
        if (applicationUser.Email == null || applicationUser.UserName == null)
            throw new InvalidOperationException("ApplicationUser must have Email and UserName");

        var email = Email.Create(applicationUser.Email);
        var userName = UserName.Create(applicationUser.UserName);

        return applicationUser.Role switch
        {
            Domain.Enums.UserRole.Teacher => User.CreateTeacher(
                applicationUser.Id,
                email,
                userName
            ),
            Domain.Enums.UserRole.Student => User.CreateStudent(
                applicationUser.Id,
                email,
                userName
            ),
            Domain.Enums.UserRole.Admin => User.CreateAdmin(applicationUser.Id, email, userName),
            Domain.Enums.UserRole.Staff => User.CreateStaff(applicationUser.Id, email, userName),
            _ => throw new ArgumentException($"Invalid role: {applicationUser.Role}"),
        };
    }

    /// <summary>
    /// Update ApplicationUser from Domain User entity
    /// </summary>
    public static void UpdateFromDomainUser(this ApplicationUser applicationUser, User domainUser)
    {
        applicationUser.Email = domainUser.Email.Value;
        applicationUser.UserName = domainUser.UserName.Value;
        applicationUser.Role = domainUser.Role;
        applicationUser.Status = domainUser.Status;
        applicationUser.UpdatedAt = domainUser.UpdatedAt;
        applicationUser.LastLoginAt = domainUser.LastLoginAt;
        applicationUser.EmailConfirmedAt = domainUser.EmailConfirmedAt;
    }

    /// <summary>
    /// Create ApplicationUser from Domain User entity
    /// </summary>
    public static ApplicationUser ToApplicationUser(this User domainUser)
    {
        return new ApplicationUser
        {
            Id = domainUser.Id,
            Email = domainUser.Email.Value,
            UserName = domainUser.UserName.Value,
            Role = domainUser.Role,
            Status = domainUser.Status,
            CreatedAt = domainUser.CreatedAt,
            UpdatedAt = domainUser.UpdatedAt,
            LastLoginAt = domainUser.LastLoginAt,
            EmailConfirmedAt = domainUser.EmailConfirmedAt,
        };
    }
}
