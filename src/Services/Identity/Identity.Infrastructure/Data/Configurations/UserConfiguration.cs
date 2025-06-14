using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        // Configure Value Objects
        builder.Property(u => u.Email)
            .HasConversion(ValueObjectConverters.EmailConverter)
            .HasColumnName("Email")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(u => u.UserName)
            .HasConversion(ValueObjectConverters.UserNameConverter)
            .HasColumnName("UserName")
            .HasMaxLength(50)
            .IsRequired();

        // Configure Enums
        builder.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(u => u.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        // Configure DateTime properties
        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.UpdatedAt)
            .IsRequired();

        builder.Property(u => u.LastLoginAt);
        builder.Property(u => u.EmailConfirmedAt);

        // Configure relationships
        builder.HasOne(u => u.TeacherProfile)
            .WithOne()
            .HasForeignKey<TeacherProfile>(tp => tp.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.StudentProfile)
            .WithOne()
            .HasForeignKey<StudentProfile>(sp => sp.Id)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.UserName).IsUnique();
        builder.HasIndex(u => u.Role);
        builder.HasIndex(u => u.Status);

        // Domain Events (ignore for persistence)
        builder.Ignore(u => u.DomainEvents);
    }
}