using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations
{
    public class UserConfiguration : BaseGuidEntityConfiguration<User>
    {
        public override void Configure(EntityTypeBuilder<User> builder)
        {
            // Apply base entity configuration
            base.Configure(builder);

            // Table mapping
            builder.ToTable("User")
                .HasDiscriminator<UserRole>("UserRole")
                .HasValue<User>(UserRole.Guest)
                .HasValue<Student>(UserRole.Student)
                .HasValue<Teacher>(UserRole.Teacher);

            builder.Property(s => s.Id).ValueGeneratedNever();

            // Configure properties
            builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
            builder.Property(s => s.Email).IsRequired().HasMaxLength(200);
            builder.Property(s => s.ImageUrl).HasMaxLength(500);

            builder.HasIndex(s => s.Email).IsUnique();
        }
    }
}
