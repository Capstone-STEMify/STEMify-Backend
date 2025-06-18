using Contracts.Domains;

namespace Identity.Domain.Entities;

public class TeacherProfile : EntityBase<Guid>
{
    private TeacherProfile() { } // For EF Core

    private TeacherProfile(
        Guid id,
        string firstName,
        string lastName,
        string? bio,
        string? specialization
    )
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Bio = bio;
        Specialization = specialization;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string? Bio { get; private set; }
    public string? Specialization { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Factory method
    public static TeacherProfile Create(
        Guid userId,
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

        var profile = new TeacherProfile(userId, firstName, lastName, bio, specialization);

        // Domain events will be handled by the User aggregate root
        return profile;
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

        if (!string.IsNullOrEmpty(firstName) && firstName != FirstName)
        {
            FirstName = firstName;
            updatedFields.Add(nameof(FirstName));
        }

        if (!string.IsNullOrEmpty(lastName) && lastName != LastName)
        {
            LastName = lastName;
            updatedFields.Add(nameof(LastName));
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
            // Domain events will be handled by the User aggregate root
        }
    }

    public void UpdateSpecialization(string specialization)
    {
        if (Specialization != specialization)
        {
            Specialization = specialization;
            UpdatedAt = DateTime.UtcNow;
            // Domain events will be handled by the User aggregate root
        }
    }

    // Computed properties
    public string FullName => $"{FirstName} {LastName}";

    public bool HasSpecialization() => !string.IsNullOrWhiteSpace(Specialization);

    public bool IsProfileComplete() => HasSpecialization() && !string.IsNullOrWhiteSpace(Bio);
}
