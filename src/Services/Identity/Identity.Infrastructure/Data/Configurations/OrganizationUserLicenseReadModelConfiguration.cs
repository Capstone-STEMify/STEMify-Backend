using Identity.Application.ReadModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class OrganizationUserLicenseReadModelConfiguration
    : IEntityTypeConfiguration<OrganizationUserLicenseReadModel>
{
    public void Configure(EntityTypeBuilder<OrganizationUserLicenseReadModel> builder)
    {
        builder.ToTable("OrganizationUserLicenseReadModels");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrganizationId)
            .IsRequired();

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.HasActiveStudentLicense)
            .IsRequired();

        builder.Property(x => x.HasActiveTeacherLicense)
            .IsRequired();

        builder.Property(x => x.HasActiveAdminLicense)
            .IsRequired();

        builder.Property(x => x.LastUpdatedAt)
            .IsRequired();
    }
}


