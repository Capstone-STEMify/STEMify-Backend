using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("StudentProfiles");

        builder.HasKey(sp => sp.Id);

        // Configure FullName Value Object
        builder.Property(sp => sp.FullName)
            .HasConversion(ValueObjectConverters.FullNameConverter)
            .HasColumnName("FullName")
            .HasMaxLength(100)
            .IsRequired();

        // Configure other properties
        builder.Property(sp => sp.DateOfBirth)
            .IsRequired();

        builder.Property(sp => sp.Major)
            .HasMaxLength(100);

        builder.Property(sp => sp.Bio)
            .HasMaxLength(500);

        builder.Property(sp => sp.CreatedAt)
            .IsRequired();

        builder.Property(sp => sp.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(sp => sp.Major);
        builder.HasIndex(sp => sp.DateOfBirth);
    }
}