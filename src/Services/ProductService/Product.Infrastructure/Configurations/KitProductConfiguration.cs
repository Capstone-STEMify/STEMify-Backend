using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Enums;

namespace Product.Infrastructure.Configurations
{
    public class KitProductConfiguration : IEntityTypeConfiguration<Domain.Entities.KitProduct>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.KitProduct> builder)
        {
            builder.ToTable("KitProducts");

            builder.Property(k => k.KitId)
            .IsRequired();

            builder.Property(k => k.Price)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(k => k.StockQuantity).IsRequired();
            builder.Property(k => k.Weight).IsRequired();
            builder.Property(k => k.Dimensions)
            .HasMaxLength(255);

            builder.Property(k => k.IsPreOrder)
               .HasDefaultValue(false);

            builder
            .Property(c => c.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (KitProductStatus)Enum.Parse(typeof(KitProductStatus), status)
            )
            .HasDefaultValue(KitProductStatus.Draft)
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

            builder.HasMany(c => c.KitComponents)
               .WithOne(k => k.KitProduct)
               .HasForeignKey(c => c.KitId)
               .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
