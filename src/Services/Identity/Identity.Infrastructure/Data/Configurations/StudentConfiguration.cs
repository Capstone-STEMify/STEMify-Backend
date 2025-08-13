using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for Student entity in TPT inheritance hierarchy
    /// Configures the derived table and student-specific properties
    /// </summary>
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Configure derived table for TPT
            builder.ToTable("Students");

            // Configure student-specific properties
            ConfigureStringProperties(builder);

            // Configure date properties
            ConfigureDateProperties(builder);

            // Configure indexes for performance
            ConfigureIndexes(builder);

            // Configure computed properties to ignore
            ConfigureIgnoredProperties(builder);
        }

        /// <summary>
        /// Configure string properties with validation and constraints
        /// </summary>
        private static void ConfigureStringProperties(EntityTypeBuilder<Student> builder)
        {
            builder
                .Property(s => s.FirstName)
                .HasColumnName("FirstName")
                .HasMaxLength(50)
                .IsRequired()
                .HasComment("Student first name");

            builder
                .Property(s => s.LastName)
                .HasColumnName("LastName")
                .HasMaxLength(50)
                .IsRequired()
                .HasComment("Student last name");

            builder
                .Property(s => s.Bio)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)")
                .HasComment("Student biography/description");

            builder
                .Property(s => s.Major)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)")
                .HasComment("Student major/field of study");
        }

        /// <summary>
        /// Configure date properties with proper defaults and comments
        /// </summary>
        private static void ConfigureDateProperties(EntityTypeBuilder<Student> builder)
        {
            builder.Property(s => s.DateOfBirth).IsRequired().HasComment("Student date of birth");
        }

        /// <summary>
        /// Configure indexes for common query patterns
        /// </summary>
        private static void ConfigureIndexes(EntityTypeBuilder<Student> builder)
        {
            // Index on major for filtering students by field of study
            builder.HasIndex(s => s.Major).HasDatabaseName("IX_Students_Major");

            // Index on date of birth for age-based queries
            builder.HasIndex(s => s.DateOfBirth).HasDatabaseName("IX_Students_DateOfBirth");

            // Index on full name for searching
            builder
                .HasIndex(s => new { s.FirstName, s.LastName })
                .HasDatabaseName("IX_Students_FullName");
        }

        /// <summary>
        /// Configure properties to ignore in database mapping
        /// </summary>
        private static void ConfigureIgnoredProperties(EntityTypeBuilder<Student> builder)
        {
            // Ignore computed properties
            builder.Ignore(s => s.FullName);
        }
    }
}
