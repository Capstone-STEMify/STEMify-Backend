using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;

namespace Identity.Domain.Services;

public interface IUserDomainService
{
    /// <summary>
    /// Validates if a user can be created with given email and username
    /// </summary>
    Task<bool> CanCreateUserAsync(Email email, UserName userName);
    
    /// <summary>
    /// Validates if a user can change their role
    /// </summary>
    bool CanChangeRole(UserRole currentRole, UserRole newRole, UserRole requestedByRole);
    
    /// <summary>
    /// Validates if a user can access specific resources based on their role
    /// </summary>
    bool CanAccessResource(UserRole userRole, string resourceName);
    
    /// <summary>
    /// Determines if a profile is required for the given role
    /// </summary>
    bool IsProfileRequired(UserRole role);
    
    /// <summary>
    /// Validates business rules for user activation
    /// </summary>
    bool CanActivateUser(UserStatus currentStatus, UserRole role);
} 