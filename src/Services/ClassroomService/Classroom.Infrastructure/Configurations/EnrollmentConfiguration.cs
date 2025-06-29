using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace Classroom.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Enrollment entity
/// Defines student enrollment in classrooms with proper constraints
/// </summary>
public class EnrollmentConfiguration : BaseIntEntityConfiguration<Enrollment>
{
    public override void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        // Apply base entity configuration
        base.Configure(builder);

        // Table mapping
        builder.ToTable("Enrollment");

        // Configure foreign key properties
        ConfigureForeignKeys(builder);

        // Configure enum properties
        ConfigureEnums(builder);

        // Configure unique constraints
        ConfigureConstraints(builder);

        // Configure indexes for performance
        ConfigureIndexes(builder);

        // Configure navigation property: LessonProgress
        builder
            .HasMany(e => e.LessonProgress)
            .WithOne(e => e.Enrollment) 
            .HasForeignKey(lp => lp.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    /// <summary>
    /// Configure foreign key properties
    /// </summary>
    private static void ConfigureForeignKeys(EntityTypeBuilder<Enrollment> builder)
    {
        builder.Property(e => e.CourseId).IsRequired().HasComment("Foreign key to course");

        builder
            .Property(e => e.StudentId)
            .IsRequired()
            .HasComment("Foreign key to student (Identity service)");

        // Note: StudentId references Identity service, so no direct FK constraint
    }

    /// <summary>
    /// Configure enum properties with proper conversion
    /// </summary>
    private static void ConfigureEnums(EntityTypeBuilder<Enrollment> builder)
    {
        builder
            .Property(e => e.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (EnrollmentStatus)Enum.Parse(typeof(EnrollmentStatus), status)
            )
            .HasColumnType("varchar(50)")
            .HasComment("Enrollment status (InProgress, Compeleted)");
    }

    /// <summary>
    /// Configure unique constraints to prevent duplicate enrollments
    /// </summary>
    private static void ConfigureConstraints(EntityTypeBuilder<Enrollment> builder)
    {
        // Ensure a student can only be enrolled once per classroom
        builder
            .HasIndex(e => new { e.CourseId, e.StudentId })
            .IsUnique()
            .HasDatabaseName("IX_Enrollments_CourseStudent_Unique");
    }

    /// <summary>
    /// Configure indexes for query performance
    /// </summary>
    private static void ConfigureIndexes(EntityTypeBuilder<Enrollment> builder)
    {
        // Index for finding enrollments by classroom
        builder.HasIndex(e => e.CourseId).HasDatabaseName("IX_Enrollments_CourseId");

        // Index for finding enrollments by student
        builder.HasIndex(e => e.StudentId).HasDatabaseName("IX_Enrollments_StudentId");

        // Index for filtering by status
        builder.HasIndex(e => e.Status).HasDatabaseName("IX_Enrollments_Status");
    }
}
