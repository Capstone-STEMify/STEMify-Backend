using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for Teacher entity in TPT inheritance hierarchy
    /// Configures the derived table and teacher-specific properties
    /// </summary>
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            // Configure derived table for TPT
            builder.ToTable("Teachers");

            // Configure teacher-specific properties
            ConfigureStringProperties(builder);

            // Configure indexes for performance
            ConfigureIndexes(builder);

            // Configure computed properties to ignore
            ConfigureIgnoredProperties(builder);
        }

        /// <summary>
        /// Configure string properties with validation and constraints
        /// </summary>
        private static void ConfigureStringProperties(EntityTypeBuilder<Teacher> builder)
        {
            builder
                .Property(t => t.FirstName)
                .HasColumnName("FirstName")
                .HasMaxLength(50)
                .IsRequired()
                .HasComment("Teacher first name");

            builder
                .Property(t => t.LastName)
                .HasColumnName("LastName")
                .HasMaxLength(50)
                .IsRequired()
                .HasComment("Teacher last name");

            builder
                .Property(t => t.Bio)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)")
                .HasComment("Teacher biography/description");

            builder
                .Property(t => t.Specialization)
                .HasMaxLength(200)
                .HasColumnType("varchar(200)")
                .HasComment("Teacher specialization/subject area");
        }

        /// <summary>
        /// Configure indexes for common query patterns
        /// </summary>
        private static void ConfigureIndexes(EntityTypeBuilder<Teacher> builder)
        {
            // Index on specialization for searching teachers by subject
            builder.HasIndex(t => t.Specialization).HasDatabaseName("IX_Teachers_Specialization");

            // Index on full name for searching
            builder
                .HasIndex(t => new { t.FirstName, t.LastName })
                .HasDatabaseName("IX_Teachers_FullName");
        }

        /// <summary>
        /// Configure properties to ignore in database mapping
        /// </summary>
        private static void ConfigureIgnoredProperties(EntityTypeBuilder<Teacher> builder)
        {
            // Ignore computed properties
            builder.Ignore(t => t.FullName);
        }
    }
}
