using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Entities;

namespace Product.Infrastructure.Configurations
{
    public class ProductConfiguration : BaseIntEntityConfiguration<Domain.Entities.Product>
    {
        public override void Configure(EntityTypeBuilder<Domain.Entities.Product> builder)
        {
            base.Configure(builder);
            builder.ToTable("Products");

            builder
            .Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnType("varchar(255)")
            .HasComment("Product display name");

            builder.Property(k => k.Sku).HasMaxLength(50);

            builder.Property(p => p.ImageUrl)
            .HasMaxLength(500);

            builder.Property(c => c.CreatedByUserId)
            .IsRequired()
            .HasComment("Foreign key to user (Identity service)"); ;

        }
    }
}
