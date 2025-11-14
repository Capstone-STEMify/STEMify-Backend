using Identity.Domain.Enums;
using Identity.Domain.Events;
using System;

namespace Identity.Domain.Entities;


[Obsolete("Student class is deprecated. Use OrganizationUser with OrganizationRole.Student instead. This class is kept only for backward compatibility during migration.")]
public class Student : ApplicationUser
{
    private Student() { }

    private Student(
        Guid id,
        string email,
        string userName,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string? bio,
        string? major
    )
        : base(id, email, userName, UserRole.Member)
    {
        FirstName = firstName;
        LastName = lastName;
        UpdateFullName();
        DateOfBirth = dateOfBirth;
        Bio = bio;
        Major = major;
    }

    public override string FirstName { get; protected set; } = null!;
    public override string LastName { get; protected set; } = null!;
    public DateTime DateOfBirth { get; private set; }
    public string? Bio { get; private set; }
    public string? Major { get; private set; }
    public override string FullName { get; protected set; } = string.Empty;

    private void UpdateFullName()
    {
        FullName = $"{FirstName} {LastName}".Trim();
    }

    public static Student Create(
        Guid id,
        string email,
        string userName,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string? bio = null,
        string? major = null
    )
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));
        if (dateOfBirth > DateTime.Today)
            if (dateOfBirth > DateTime.Today)
                throw new ArgumentException(
                    "Date of birth cannot be in the future",
                    nameof(dateOfBirth)
                );

        var student = new Student(
            id,
            email,
            userName,
            firstName,
            lastName,
            dateOfBirth,
            bio,
            major
        );
        student.AddDomainEvent(
            new UserCreatedEvent(id, email, userName, UserRole.Member.ToString(), DateTime.UtcNow)
        );
        return student;
    }

    public void UpdateProfile(
        string? firstName = null,
        string? lastName = null,
        DateTime? dateOfBirth = null,
        string? bio = null,
        string? major = null
    )
    {
        var updatedFields = new List<string>();

        bool nameChanged = false;

        if (!string.IsNullOrEmpty(firstName) && firstName != FirstName)
        {
            FirstName = firstName;
            updatedFields.Add(nameof(FirstName));
            nameChanged = true;
        }

        if (!string.IsNullOrEmpty(lastName) && lastName != LastName)
        {
            LastName = lastName;
            updatedFields.Add(nameof(LastName));
            nameChanged = true;
        }

        if (nameChanged)
        {
            UpdateFullName();
        }

        if (dateOfBirth.HasValue && dateOfBirth != DateOfBirth)
        {
            if (CalculateAge(dateOfBirth.Value) < 16)
                throw new ArgumentException(
                    "Student must be at least 16 years old",
                    nameof(dateOfBirth)
                );
            if (dateOfBirth > DateTime.Today)
                throw new ArgumentException(
                    "Date of birth cannot be in the future",
                    nameof(dateOfBirth)
                );

            DateOfBirth = dateOfBirth.Value;
            updatedFields.Add(nameof(DateOfBirth));
        }

        if (bio != Bio)
        {
            Bio = bio;
            updatedFields.Add(nameof(Bio));
        }

        if (major != Major)
        {
            Major = major;
            updatedFields.Add(nameof(Major));
        }

        if (updatedFields.Count > 0)
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public int GetAge() => CalculateAge(DateOfBirth);

    public void UpdateMajor(string? major)
    {
        if (Major != major)
        {
            Major = major;
            SetUpdatedAt();
        }
    }

    public bool HasMajor() => !string.IsNullOrWhiteSpace(Major);

    public bool IsProfileComplete() => HasMajor() && !string.IsNullOrWhiteSpace(Bio);

    public bool IsAdult() => GetAge() >= 18;

    private static int CalculateAge(DateTime dateOfBirth)
    {
        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age))
            age--;
        return age;
    }
}
