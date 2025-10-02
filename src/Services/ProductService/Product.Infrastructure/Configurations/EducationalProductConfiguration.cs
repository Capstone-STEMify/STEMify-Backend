using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Enums;

namespace Product.Infrastructure.Configurations
{
    public class EducationalProductConfiguration : IEntityTypeConfiguration<Domain.Entities.EducationalProduct>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.EducationalProduct> builder)
        {
            builder.ToTable("EducationalProducts");

            builder.Property(p => p.ResourceId)
               .IsRequired();

            builder
            .Property(c => c.ResourceType)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (ResourceType)Enum.Parse(typeof(ResourceType), status)
            )
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

            builder.Property(p => p.Price)
               .HasColumnType("decimal(10,2)")
               .IsRequired();

            builder
            .Property(c => c.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (EducationalProductStatus)Enum.Parse(typeof(EducationalProductStatus), status)
            )
            .HasDefaultValue(EducationalProductStatus.Draft)
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");
        }
    }
}
