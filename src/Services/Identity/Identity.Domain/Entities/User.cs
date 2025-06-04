using Contracts.Domains;
using Identity.Domain.ValueObjects;
using Identity.Domain.Events;
using Identity.Domain.Enums;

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
        
        user.AddDomainEvent(new UserCreatedEvent(
            id,
            email,
            userName,
            UserRole.Teacher.ToString(),
            DateTime.UtcNow
        ));

        return user;
    }

    public static User CreateStudent(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Student);
        
        user.AddDomainEvent(new UserCreatedEvent(
            id,
            email,
            userName,
            UserRole.Student.ToString(),
            DateTime.UtcNow
        ));

        return user;
    }

    public static User CreateStaff(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Staff);
        
        user.AddDomainEvent(new UserCreatedEvent(
            id,
            email,
            userName,
            UserRole.Staff.ToString(),
            DateTime.UtcNow
        ));

        return user;
    }

    public static User CreateAdmin(Guid id, Email email, UserName userName)
    {
        var user = new User(id, email, userName, UserRole.Admin);
        
        user.AddDomainEvent(new UserCreatedEvent(
            id,
            email,
            userName,
            UserRole.Admin.ToString(),
            DateTime.UtcNow
        ));

        return user;
    }

    // Business methods
    public void Activate(string? activatedBy = null)
    {
        if (Status == UserStatus.Active)
            return;

        if (Status == UserStatus.Deleted)
            throw new InvalidOperationException("Không thể kích hoạt người dùng đã bị xóa");

        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserActivatedEvent(
            Id,
            Email,
            DateTime.UtcNow,
            activatedBy
        ));
    }

    public void Login(string? ipAddress = null, string? userAgent = null)
    {
        if (Status != UserStatus.Active)
            throw new InvalidOperationException("Chỉ người dùng đang hoạt động mới có thể đăng nhập");

        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserLoggedInEvent(
            Id,
            Email,
            DateTime.UtcNow,
            ipAddress,
            userAgent
        ));
    }

    public void CreateTeacherProfile(FullName fullName, string? bio = null, string? specialization = null)
    {
        if (Role != UserRole.Teacher)
            throw new InvalidOperationException("Chỉ giáo viên mới có thể tạo profile giáo viên");

        if (TeacherProfile != null)
            throw new InvalidOperationException("Profile giáo viên đã tồn tại");

        TeacherProfile = TeacherProfile.Create(Id, fullName, bio, specialization);
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserProfileUpdatedEvent(
            Id,
            nameof(TeacherProfile),
            "Created",
            UpdatedAt
        ));
    }

    public void CreateStudentProfile(FullName fullName, DateTime dateOfBirth, string? bio = null, string? major = null)
    {
        if (Role != UserRole.Student)
            throw new InvalidOperationException("Chỉ học sinh mới có thể tạo profile học sinh");

        if (StudentProfile != null)
            throw new InvalidOperationException("Profile học sinh đã tồn tại");

        StudentProfile = StudentProfile.Create(Id, fullName, dateOfBirth, bio, major);
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UserProfileUpdatedEvent(
            Id,
            nameof(StudentProfile),
            "Created",
            UpdatedAt
        ));
    }

    // Business logic methods
    public bool IsActive() => Status == UserStatus.Active;
    public bool IsEmailConfirmed() => EmailConfirmedAt.HasValue;
    public bool CanLogin() => Status == UserStatus.Active && IsEmailConfirmed();
} 