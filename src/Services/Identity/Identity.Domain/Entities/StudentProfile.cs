using Contracts.Domains;

namespace Identity.Domain.Entities;

public class StudentProfile : EntityBase<Guid>
{
    private StudentProfile() { } // For EF Core

    private StudentProfile(
        Guid id,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string? bio,
        string? major
    )
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Bio = bio;
        Major = major;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string? Bio { get; private set; }
    public string? Major { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Factory method
    public static StudentProfile Create(
        Guid userId,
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

        // Business rule: Student must be at least 16 years old
        if (CalculateAge(dateOfBirth) < 16)
            throw new ArgumentException(
                "Student must be at least 16 years old",
                nameof(dateOfBirth)
            );

        if (dateOfBirth > DateTime.Today)
            throw new ArgumentException(
                "Date of birth cannot be in the future",
                nameof(dateOfBirth)
            );

        var profile = new StudentProfile(userId, firstName, lastName, dateOfBirth, bio, major);

        // Domain events will be handled by the User aggregate root
        return profile;
    }

    // Business methods
    public void UpdateProfile(
        string? firstName = null,
        string? lastName = null,
        DateTime? dateOfBirth = null,
        string? bio = null,
        string? major = null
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
            // Domain events will be handled by the User aggregate root
        }
    }

    public void UpdateMajor(string major)
    {
        if (Major != major)
        {
            Major = major;
            UpdatedAt = DateTime.UtcNow;
            // Domain events will be handled by the User aggregate root
        }
    }

    // Computed properties
    public string FullName => $"{FirstName} {LastName}";

    // Business logic methods
    public int GetAge() => CalculateAge(DateOfBirth);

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
