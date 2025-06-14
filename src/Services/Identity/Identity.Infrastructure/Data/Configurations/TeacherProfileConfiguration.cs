using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class TeacherProfileConfiguration : IEntityTypeConfiguration<TeacherProfile>
{
    public void Configure(EntityTypeBuilder<TeacherProfile> builder)
    {
        builder.ToTable("TeacherProfiles");

        builder.HasKey(tp => tp.Id);

        // Configure FullName Value Object
        builder.Property(tp => tp.FullName)
            .HasConversion(ValueObjectConverters.FullNameConverter)
            .HasColumnName("FullName")
            .HasMaxLength(100)
            .IsRequired();

        // Configure other properties
        builder.Property(tp => tp.Specialization)
            .HasMaxLength(200);

        builder.Property(tp => tp.Bio)
            .HasMaxLength(500);

        builder.Property(tp => tp.CreatedAt)
            .IsRequired();

        builder.Property(tp => tp.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(tp => tp.Specialization);
    }
}