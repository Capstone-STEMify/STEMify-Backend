using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace Classroom.Infrastructure.Configurations
{
    public class CourseConfiguration : BaseIntEntityConfiguration<Course>
    {
        public override void Configure(EntityTypeBuilder<Course> builder)
        {
            // Apply base entity configuration
            base.Configure(builder);

            // Table mapping
            builder.ToTable("Course");

            // Configure ID property
            builder.Property(s => s.Id).ValueGeneratedNever();

            // Configure string properties
            ConfigureStringProperties(builder);

            // Configure enum properties
            ConfigureEnumProperties(builder);

            // Configure ralationships
            ConfigureRelationships(builder);
        }

        /// <summary>
        /// Configure string properties with validation and constraints
        /// </summary>
        private static void ConfigureStringProperties(EntityTypeBuilder<Course> builder)
        {
            builder
                .Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnType("varchar(255)")
                .HasComment("Course title");

            builder
                .Property(a => a.Slug)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnType("varchar(255)")
                .HasComment("Course slug");

            builder
                .Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(1000)
                .HasColumnType("varchar(1000)")
                .HasComment("Course Description");

            builder
                .Property(a => a.ImageUrl)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)")
                .HasComment("Optional file attachment URL");

            builder
                .Property(a => a.AgeRangeLabel)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)")
                .HasComment("Age range");
        }

        /// <summary>
        /// Configure relationships with other entities
        /// </summary>
        private static void ConfigureRelationships(EntityTypeBuilder<Course> builder)
        {
            // One-to-many: Course -> ClassroomResources
            builder
                .HasMany(c => c.ClassroomResources)
                .WithOne(r => r.Course)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Cascade) // When course deleted, delete classroom resource
                .HasConstraintName("FK_ClassroomResources_Course");
        }

        /// <summary>
        /// Configure enum properties with proper conversion
        /// </summary>
        private static void ConfigureEnumProperties(
            EntityTypeBuilder<Course> builder
        )
        {
            builder
                .Property(c => c.Status)
                .IsRequired()
                .HasConversion(
                    status => status.ToString(),
                    status => (CourseStatus)Enum.Parse(typeof(CourseStatus), status)
                )
                .HasColumnType("varchar(50)");
        }
    }
}
