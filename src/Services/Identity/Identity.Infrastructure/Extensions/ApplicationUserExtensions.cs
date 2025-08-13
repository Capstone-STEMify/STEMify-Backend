using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Identity;

namespace Identity.Infrastructure.Extensions;

public static class ApplicationUserExtensions
{
    // TODO: All methods will be refactored in next task for TPT inheritance
    // Temporarily commented out to allow TPT infrastructure setup

    /// <summary>
    /// Convert ApplicationUser to Domain User entity
    /// TODO: Update for TPT inheritance in next task
    /// </summary>
    public static ApplicationUser ToDomainUser(this ApplicationUser applicationUser)
    {
        throw new NotImplementedException(
            "Will be implemented in next task with proper TPT inheritance"
        );
    }

    /// <summary>
    /// Update ApplicationUser from Domain User entity
    /// TODO: Update for TPT inheritance in next task
    /// </summary>
    public static void UpdateFromDomainUser(
        this ApplicationUser applicationUser,
        ApplicationUser domainUser
    )
    {
        throw new NotImplementedException(
            "Will be implemented in next task with proper TPT inheritance"
        );
    }

    /// <summary>
    /// Create ApplicationUser from Domain User entity
    /// TODO: Update for TPT inheritance in next task
    /// </summary>
    public static ApplicationUser ToApplicationUser(this ApplicationUser domainUser)
    {
        throw new NotImplementedException(
            "Will be implemented in next task with proper TPT inheritance"
        );
    }
}
