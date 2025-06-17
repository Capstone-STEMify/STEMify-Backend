using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations
{
    public class TeacherConfiguration : BaseGuidEntityConfiguration<Teacher>
    {
        public override void Configure(EntityTypeBuilder<Teacher> builder)
        {
            // Apply base entity configuration
            base.Configure(builder);

            // Table mapping
            builder.ToTable("Teachers");

            builder.Property(s => s.Id).ValueGeneratedNever();

            // Configure properties
            builder
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("Name of the teacher");

            builder
                .Property(s => s.ImageUrl)
                .HasMaxLength(500)
                .HasComment("URL of the teacher's image");

            // configure relationships
            // One-to-many: Teacher -> Classrooms
            builder
                .HasMany(c => c.Classrooms)
                .WithOne(e => e.Teacher)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Classrooms_Teacher");
        }
    }
}
