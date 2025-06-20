using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations
{
    public class StudentConfiguration : BaseGuidEntityConfiguration<Student>
    {
        public override void Configure(EntityTypeBuilder<Student> builder)
        {
            // Apply base entity configuration
            base.Configure(builder);

            // Table mapping
            builder.ToTable("Students");

            builder.Property(s => s.Id).ValueGeneratedNever();

            // Configure properties
            builder
                .Property(s => s.StudentName)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("Name of the student");
            builder
                .Property(s => s.StudentImageUrl)
                .HasMaxLength(500)
                .HasComment("URL of the student's image");

            // configure relationships
            // One-to-many: student -> enrollment
            builder
                .HasMany(c => c.Enrollments)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Enrollments_Student");
        }
    }
}
