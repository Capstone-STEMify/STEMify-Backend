using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Product.Infrastructure.Configurations
{
    public class InventoryReservationConfiguration : BaseIntEntityConfiguration<Domain.Entities.InventoryReservation>
    {
        public override void Configure(EntityTypeBuilder<Domain.Entities.InventoryReservation> builder)
        {
            base.Configure(builder);
            builder.ToTable("InventoryReservations");

            builder.Property(c => c.ProductId)
            .IsRequired();
        }
    }
}
