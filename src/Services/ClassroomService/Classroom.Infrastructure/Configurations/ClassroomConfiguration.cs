using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Classroom.Infrastructure.Configurations
{
    public class ClassroomConfiguration : BaseEntityConfiguration<Domain.Entities.Classroom>
    {
        public override void Configure(EntityTypeBuilder<Domain.Entities.Classroom> builder)
        {
            // Apply base entity rules
            base.Configure(builder);

            // Table mapping
            builder.ToTable("Classroom");

            // Property configurations
            builder.Property(sc => sc.Name)
                .IsRequired()
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(sc => sc.Grade)
               .IsRequired()
               .HasColumnType("varchar(50)")
               .HasMaxLength(50);

            builder.Property(sc => sc.Description)
               .HasColumnType("varchar(1000)")
               .HasMaxLength(1000);

            builder.Property(sc => sc.StartDate)
              .IsRequired();

            builder.Property(sc => sc.EndDate)
              .IsRequired();

            builder.Property(sc => sc.ClassCode)
               .IsRequired()
               .HasColumnType("varchar(100)")
               .HasMaxLength(100);
            builder.HasIndex(sc => sc.ClassCode)
               .IsUnique();

            builder.Property(sc => sc.CoverImageUrl)
               .HasColumnType("varchar(200)")
               .HasMaxLength(200);

            builder.Property(c => c.Status)
                    .HasConversion(
                    c => c.ToString(),
                    c => (ClassroomStatus)Enum.Parse(typeof(ClassroomStatus), c))
                    .HasColumnType("varchar(50)");

            // Relationships
            builder.HasMany(j => j.Resources)
                   .WithOne(t => t.Classroom)
                   .HasForeignKey(j => j.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(j => j.Enrollments)
                   .WithOne(t => t.Classroom)
                   .HasForeignKey(j => j.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(j => j.Annoucements)
                   .WithOne(t => t.Classroom)
                   .HasForeignKey(j => j.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
