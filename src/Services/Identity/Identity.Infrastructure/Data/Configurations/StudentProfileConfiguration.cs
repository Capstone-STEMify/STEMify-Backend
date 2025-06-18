using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for StudentProfile entity
/// Defines database mapping and constraints for student-specific properties
/// </summary>
public class StudentProfileConfiguration : BaseGuidEntityConfiguration<StudentProfile>
{
    public override void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        // Apply base entity configuration (ID, common properties)
        base.Configure(builder);

        // Table mapping
        builder.ToTable("StudentProfiles");

        // Configure string properties with appropriate constraints
        ConfigureStringProperties(builder);

        // Configure date properties
        ConfigureDateProperties(builder);

        // Configure unique constraints and indexes
        ConfigureIndexes(builder);

        // Configure navigation properties and relationships
        ConfigureRelationships(builder);
    }

    /// <summary>
    /// Configure string properties with validation and constraints
    /// </summary>
    private static void ConfigureStringProperties(EntityTypeBuilder<StudentProfile> builder)
    {
        builder
            .Property(sp => sp.FirstName)
            .HasColumnName("FirstName")
            .HasMaxLength(50)
            .IsRequired()
            .HasComment("Student first name");

        builder
            .Property(sp => sp.LastName)
            .HasColumnName("LastName")
            .HasMaxLength(50)
            .IsRequired()
            .HasComment("Student last name");

        // Ignore computed property
        builder.Ignore(sp => sp.FullName);

        builder
            .Property(sp => sp.Bio)
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Student biography/description");

        builder
            .Property(sp => sp.Major)
            .HasMaxLength(100)
            .HasColumnType("varchar(100)")
            .HasComment("Student major/field of study");
    }

    /// <summary>
    /// Configure date properties with proper defaults and comments
    /// </summary>
    private static void ConfigureDateProperties(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.Property(sp => sp.DateOfBirth).IsRequired().HasComment("Student date of birth");

        builder
            .Property(sp => sp.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd()
            .HasComment("Profile creation timestamp");

        builder
            .Property(sp => sp.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate()
            .HasComment("Profile last update timestamp");
    }

    /// <summary>
    /// Configure unique constraints and indexes for performance
    /// </summary>
    private static void ConfigureIndexes(EntityTypeBuilder<StudentProfile> builder)
    {
        // Index on major for filtering
        builder.HasIndex(sp => sp.Major).HasDatabaseName("IX_StudentProfiles_Major");

        // Index on date of birth for age-based queries
        builder.HasIndex(sp => sp.DateOfBirth).HasDatabaseName("IX_StudentProfiles_DateOfBirth");

        // Index on creation date for reports
        builder.HasIndex(sp => sp.CreatedAt).HasDatabaseName("IX_StudentProfiles_CreatedAt");
    }

    /// <summary>
    /// Configure navigation properties and relationships
    /// </summary>
    private static void ConfigureRelationships(EntityTypeBuilder<StudentProfile> builder)
    {
        // StudentProfile -> User (One-to-One)
        // This relationship is configured in UserConfiguration
        // Foreign key is defined on StudentProfile.Id
    }
}
