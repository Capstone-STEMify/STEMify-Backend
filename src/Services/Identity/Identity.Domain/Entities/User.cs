using Contracts.Domains;
using Identity.Domain.Enums;
using Identity.Domain.Events;
using Identity.Domain.ValueObjects;

namespace Identity.Domain.Entities;

public class User : AggregateRoot<Guid>
{
    private User() { } // For EF Core

    private User(Guid id, Email email, UserName userName, UserRole role)
    {
        Id = id;
        Email = email;
        UserName = userName;
        Role = role;
        Status = UserStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public Email Email { get; private set; } = null!;
    public UserName UserName { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public UserStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public DateTime? EmailConfirmedAt { get; private set; }

    // Navigation properties for TPT
    public TeacherProfile? TeacherProfile { get; private set; }
    public StudentProfile? StudentProfile { get; private set; }

    // Factory methods
    public static User CreateTeacher(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Teacher);

        user.AddDomainEvent(
            new UserCreatedEvent(id, email, userName, UserRole.Teacher.ToString(), DateTime.UtcNow)
        );

        return user;
    }

    public static User CreateStudent(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Student);

        user.AddDomainEvent(
            new UserCreatedEvent(id, email, userName, UserRole.Student.ToString(), DateTime.UtcNow)
        );

        return user;
    }

    public static User CreateStaff(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Staff);

        user.AddDomainEvent(
            new UserCreatedEvent(id, email, userName, UserRole.Staff.ToString(), DateTime.UtcNow)
        );

        return user;
    }

    public static User CreateAdmin(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Admin);

        user.AddDomainEvent(
            new UserCreatedEvent(id, email, userName, UserRole.Admin.ToString(), DateTime.UtcNow)
        );

        return user;
    }

    // Business methods
    public void Activate(string? activatedBy = null)
    {
        if (Status == UserStatus.Active)
            return;

        if (Status == UserStatus.Deleted)
            throw new InvalidOperationException("Cannot activate deleted user");

        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserActivatedEvent(Id, Email, DateTime.UtcNow, activatedBy));
    }

    public void Login(string? ipAddress = null, string? userAgent = null)
    {
        if (Status != UserStatus.Active)
            throw new InvalidOperationException("Only active users can log in");

        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserLoggedInEvent(Id, Email, DateTime.UtcNow, ipAddress, userAgent));
    }

    public void CreateTeacherProfile(
        string firstName,
        string lastName,
        string? bio = null,
        string? specialization = null
    )
    {
        if (Role != UserRole.Teacher)
            throw new InvalidOperationException("Only teachers can create teacher profiles");

        if (TeacherProfile != null)
            throw new InvalidOperationException("Teacher profile already exists");

        TeacherProfile = TeacherProfile.Create(Id, firstName, lastName, bio, specialization);
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(
            new UserProfileUpdatedEvent(Id, nameof(TeacherProfile), "Created", UpdatedAt)
        );
    }

    public void CreateStudentProfile(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string? bio = null,
        string? major = null
    )
    {
        if (Role != UserRole.Student)
            throw new InvalidOperationException("Only students can create student profiles.");

        if (StudentProfile != null)
            throw new InvalidOperationException("Student profile already exists");

        StudentProfile = StudentProfile.Create(Id, firstName, lastName, dateOfBirth, bio, major);
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(
            new UserProfileUpdatedEvent(Id, nameof(StudentProfile), "Created", UpdatedAt)
        );
    }

    // Update methods
    public void UpdateEmail(Email newEmail)
    {
        if (Email.Value == newEmail.Value)
            return;

        Email = newEmail;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserProfileUpdatedEvent(Id, nameof(Email), "Updated", UpdatedAt));
    }

    public void UpdateUserName(UserName newUserName)
    {
        if (UserName.Value == newUserName.Value)
            return;

        UserName = newUserName;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserProfileUpdatedEvent(Id, nameof(UserName), "Updated", UpdatedAt));
    }

    public void DeactivateUser()
    {
        if (Status == UserStatus.Disabled)
            return;

        Status = UserStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserProfileUpdatedEvent(Id, nameof(Status), "Deactivated", UpdatedAt));
    }

    public void ConfirmEmail()
    {
        if (EmailConfirmedAt.HasValue)
            return;

        EmailConfirmedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(
            new UserProfileUpdatedEvent(Id, nameof(EmailConfirmedAt), "Confirmed", UpdatedAt)
        );
    }

    // Business logic methods
    public bool IsActive() => Status == UserStatus.Active;

    public bool IsEmailConfirmed() => EmailConfirmedAt.HasValue;

    public bool CanLogin() => Status == UserStatus.Active && IsEmailConfirmed();
}
