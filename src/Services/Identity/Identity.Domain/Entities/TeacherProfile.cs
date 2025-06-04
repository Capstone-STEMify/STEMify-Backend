using Contracts.Domains;
using Identity.Domain.ValueObjects;
using Identity.Domain.Events;
using Identity.Domain.Enums;

namespace Identity.Domain.Entities;

public class TeacherProfile : EntityBase<Guid>
{
    private TeacherProfile() { } // For EF Core

    private TeacherProfile(Guid id, FullName fullName, string? bio, string? specialization)
    {
        Id = id;
        FullName = fullName;
        Bio = bio;
        Specialization = specialization;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public FullName FullName { get; private set; } = null!;
    public string? Bio { get; private set; }
    public string? Specialization { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Factory method
    public static TeacherProfile Create(Guid userId, FullName fullName, string? bio = null, string? specialization = null)
    {
        var profile = new TeacherProfile(userId, fullName, bio, specialization);
        
        // Domain events will be handled by the User aggregate root
        return profile;
    }

    // Business methods
    public void UpdateProfile(FullName? fullName = null, string? bio = null, string? specialization = null)
    {
        var updatedFields = new List<string>();

        if (fullName != null && fullName != FullName)
        {
            FullName = fullName;
            updatedFields.Add(nameof(FullName));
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

    public bool HasSpecialization() => !string.IsNullOrWhiteSpace(Specialization);
    
    public bool IsProfileComplete() => HasSpecialization() && !string.IsNullOrWhiteSpace(Bio);
}
