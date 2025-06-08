using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for ClassroomResource entity
/// Defines relationship between classrooms and resources with proper constraints
/// </summary>
public class ClassroomResourceConfiguration : BaseIntEntityConfiguration<ClassroomResource>
{
    public override void Configure(EntityTypeBuilder<ClassroomResource> builder)
    {
        // Apply base entity configuration
        base.Configure(builder);

        // Table mapping
        builder.ToTable("ClassroomResources");

        // Configure foreign key properties
        ConfigureForeignKeys(builder);

        // Configure unique constraints
        ConfigureConstraints(builder);

        // Configure indexes
        ConfigureIndexes(builder);
    }

    /// <summary>
    /// Configure foreign key properties
    /// </summary>
    private static void ConfigureForeignKeys(EntityTypeBuilder<ClassroomResource> builder)
    {
        builder.Property(cr => cr.ClassroomId)
            .IsRequired()
            .HasComment("Foreign key to classroom");

        builder.Property(cr => cr.ResourceId)
            .IsRequired()
            .HasComment("Foreign key to resource (Resource service)");

        // Note: ResourceId references Resource service, so no direct FK constraint
        // This follows microservices architecture principles
    }

    /// <summary>
    /// Configure unique constraints to prevent duplicate resource assignments
    /// </summary>
    private static void ConfigureConstraints(EntityTypeBuilder<ClassroomResource> builder)
    {
        // Ensure a resource can only be assigned once per classroom
        builder.HasIndex(cr => new { cr.ClassroomId, cr.ResourceId })
            .IsUnique()
            .HasDatabaseName("IX_ClassroomResources_ClassroomResource_Unique");
    }

    /// <summary>
    /// Configure indexes for query performance
    /// </summary>
    private static void ConfigureIndexes(EntityTypeBuilder<ClassroomResource> builder)
    {
        // Index for finding resources by classroom
        builder.HasIndex(cr => cr.ClassroomId)
            .HasDatabaseName("IX_ClassroomResources_ClassroomId");

        // Index for finding classrooms by resource
        builder.HasIndex(cr => cr.ResourceId)
            .HasDatabaseName("IX_ClassroomResources_ResourceId");
    }
}
