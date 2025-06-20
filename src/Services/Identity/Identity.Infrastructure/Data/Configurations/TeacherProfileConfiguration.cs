using Identity.Domain.Entities;
using Identity.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for TeacherProfile entity
/// Defines database mapping and constraints for teacher-specific properties
/// </summary>
public class TeacherProfileConfiguration : BaseGuidEntityConfiguration<TeacherProfile>
{
    public override void Configure(EntityTypeBuilder<TeacherProfile> builder)
    {
        // Apply base entity configuration (ID, common properties)
        base.Configure(builder);

        // Table mapping
        builder.ToTable("TeacherProfiles");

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
    private static void ConfigureStringProperties(EntityTypeBuilder<TeacherProfile> builder)
    {
        builder
            .Property(tp => tp.FirstName)
            .HasColumnName("FirstName")
            .HasMaxLength(50)
            .IsRequired()
            .HasComment("Teacher first name");

        builder
            .Property(tp => tp.LastName)
            .HasColumnName("LastName")
            .HasMaxLength(50)
            .IsRequired()
            .HasComment("Teacher last name");

        // Ignore computed property
        builder.Ignore(tp => tp.FullName);

        builder
            .Property(tp => tp.Bio)
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Teacher biography/description");

        builder
            .Property(tp => tp.Specialization)
            .HasMaxLength(200)
            .HasColumnType("varchar(200)")
            .HasComment("Teacher specialization/subject area");
    }

    /// <summary>
    /// Configure date properties with proper defaults and comments
    /// </summary>
    private static void ConfigureDateProperties(EntityTypeBuilder<TeacherProfile> builder)
    {
        builder
            .Property(tp => tp.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd()
            .HasComment("Profile creation timestamp");

        builder
            .Property(tp => tp.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate()
            .HasComment("Profile last update timestamp");
    }

    /// <summary>
    /// Configure unique constraints and indexes for performance
    /// </summary>
    private static void ConfigureIndexes(EntityTypeBuilder<TeacherProfile> builder)
    {
        // Index on specialization for searching
        builder
            .HasIndex(tp => tp.Specialization)
            .HasDatabaseName("IX_TeacherProfiles_Specialization");

        // Index on creation date for reports
        builder.HasIndex(tp => tp.CreatedAt).HasDatabaseName("IX_TeacherProfiles_CreatedAt");
    }

    /// <summary>
    /// Configure navigation properties and relationships
    /// </summary>
    private static void ConfigureRelationships(EntityTypeBuilder<TeacherProfile> builder)
    {
        builder
            .HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<TeacherProfile>(tp => tp.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
