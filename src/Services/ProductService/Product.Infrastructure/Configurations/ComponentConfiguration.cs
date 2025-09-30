using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Entities;

namespace Product.Infrastructure.Configurations
{
    public class ComponentConfiguration : IEntityTypeConfiguration<Domain.Entities.Component>
    {
        public void Configure(EntityTypeBuilder<Component> builder)
        {
            builder.ToTable("Components");

            builder.Property(c => c.Name)
              .IsRequired()
              .HasMaxLength(255);

            builder.Property(c => c.Quantity)
              .HasDefaultValue(0);

            builder.Property(c => c.IsMainComponent)
               .HasDefaultValue(false);

            builder.HasOne(c => c.Kit)
               .WithMany(k => k.Components) 
               .HasForeignKey(c => c.KitId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
