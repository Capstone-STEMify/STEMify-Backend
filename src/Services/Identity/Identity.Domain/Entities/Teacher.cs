using Identity.Domain.Enums;
using Identity.Domain.Events;
using System;

namespace Identity.Domain.Entities;


[Obsolete("Teacher class is deprecated. Use OrganizationUser with OrganizationRole.Teacher instead. This class is kept only for backward compatibility during migration.")]
public class Teacher : ApplicationUser
{
    private Teacher() { } // For EF Core

    private Teacher(
        Guid id,
        string email,
        string userName,
        string firstName,
        string lastName,
        string? bio,
        string? specialization
    )
        : base(id, email, userName, UserRole.Member)
    {
        FirstName = firstName;
        LastName = lastName;
        UpdateFullName();
        Bio = bio;
        Specialization = specialization;
    }

    // TPT required properties
    public override string FirstName { get; protected set; } = null!;
    public override string LastName { get; protected set; } = null!;

    // Teacher-specific properties
    public string? Bio { get; private set; }
    public string? Specialization { get; private set; }

    // Computed properties
    public override string FullName { get; protected set; } = string.Empty;

    private void UpdateFullName()
    {
        FullName = $"{FirstName} {LastName}".Trim();
    }

    // Factory method
    public static Teacher Create(
        Guid id,
        string email,
        string userName,
        string firstName,
        string lastName,
        string? bio = null,
        string? specialization = null
    )
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));

        var teacher = new Teacher(id, email, userName, firstName, lastName, bio, specialization);
        teacher.AddDomainEvent(
            new UserCreatedEvent(id, email, userName, UserRole.Member.ToString(), DateTime.UtcNow)
        );
        return teacher;
    }

    // Business methods
    public void UpdateProfile(
        string? firstName = null,
        string? lastName = null,
        string? bio = null,
        string? specialization = null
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

        if (bio != Bio)
        {
            Bio = bio;
            updatedFields.Add(nameof(Bio));
        }

        if (specialization != Specialization)
        {
            Specialization = specialization;
            updatedFields.Add(nameof(Specialization));
        }

        if (updatedFields.Count > 0)
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void UpdateSpecialization(string? specialization)
    {
        if (Specialization != specialization)
        {
            Specialization = specialization;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    // Business logic methods
    public bool HasSpecialization() => !string.IsNullOrWhiteSpace(Specialization);

    public bool IsProfileComplete() => HasSpecialization() && !string.IsNullOrWhiteSpace(Bio);
}
