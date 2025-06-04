using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;

namespace Identity.Domain.Services;

public class UserDomainService : IUserDomainService
{
    private readonly IUserRepository _userRepository;

    public UserDomainService(IUserRepository userRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    public async Task<bool> CanCreateUserAsync(Email email, UserName userName)
    {
        // Business rule: Email and username must be unique
        var existingUserByEmail = await _userRepository.GetByEmailAsync(email);
        if (existingUserByEmail != null)
            return false;

        var existingUserByUserName = await _userRepository.GetByUserNameAsync(userName);
        if (existingUserByUserName != null)
            return false;

        return true;
    }

    public bool CanChangeRole(UserRole currentRole, UserRole newRole, UserRole requestedByRole)
    {
        // Business rules for role changes
        
        // Same role - no change needed
        if (currentRole == newRole)
            return true;
            
        // Only Admin can promote to Admin
        if (newRole == UserRole.Admin && requestedByRole != UserRole.Admin)
            return false;
            
        // Only Admin can demote from Admin
        if (currentRole == UserRole.Admin && requestedByRole != UserRole.Admin)
            return false;
            
        // Admin can change any role
        if (requestedByRole == UserRole.Admin)
            return true;
            
        // Staff can promote Guest to Student/Teacher
        if (requestedByRole == UserRole.Staff)
        {
            return currentRole == UserRole.Guest && 
                   (newRole == UserRole.Student || newRole == UserRole.Teacher);
        }
        
        // Users cannot change their own role (except Guest can self-register as Student)
        if (currentRole == UserRole.Guest && newRole == UserRole.Student)
            return true;
            
        return false;
    }

    public bool CanAccessResource(UserRole userRole, string resourceName)
    {
        // Business rules for resource access
        return userRole switch
        {
            UserRole.Admin => true, // Admin can access everything
            UserRole.Staff => IsStaffResource(resourceName),
            UserRole.Teacher => IsTeacherResource(resourceName),
            UserRole.Student => IsStudentResource(resourceName),
            UserRole.Guest => IsGuestResource(resourceName),
            _ => false
        };
    }

    public bool IsProfileRequired(UserRole role)
    {
        // Business rule: Only Teacher and Student require profiles
        return role is UserRole.Teacher or UserRole.Student;
    }

    public bool CanActivateUser(UserStatus currentStatus, UserRole role)
    {
        // Business rules for user activation
        return currentStatus switch
        {
            UserStatus.Pending => true, // Pending users can always be activated
            UserStatus.Disabled => role != UserRole.Guest, // Disabled users can be reactivated except guests
            UserStatus.Locked => true, // Locked users can be unlocked
            UserStatus.Active => false, // Already active
            UserStatus.Deleted => false, // Deleted users cannot be reactivated
            _ => false
        };
    }

    private static bool IsStaffResource(string resourceName)
    {
        var staffResources = new[]
        {
            "UserManagement",
            "ProfileManagement", 
            "Reports",
            "SystemSettings"
        };
        
        return staffResources.Contains(resourceName);
    }

    private static bool IsTeacherResource(string resourceName)
    {
        var teacherResources = new[]
        {
            "ClassroomManagement",
            "StudentGrades",
            "TeacherProfile",
            "CourseContent"
        };
        
        return teacherResources.Contains(resourceName);
    }

    private static bool IsStudentResource(string resourceName)
    {
        var studentResources = new[]
        {
            "StudentProfile",
            "EnrollCourses",
            "ViewGrades",
            "Assignments"
        };
        
        return studentResources.Contains(resourceName);
    }

    private static bool IsGuestResource(string resourceName)
    {
        var guestResources = new[]
        {
            "PublicCourses",
            "Registration"
        };
        
        return guestResources.Contains(resourceName);
    }
}

// This interface will be moved to Application layer later
public interface IUserRepository
{
    Task<object?> GetByEmailAsync(Email email);
    Task<object?> GetByUserNameAsync(UserName userName);
} 