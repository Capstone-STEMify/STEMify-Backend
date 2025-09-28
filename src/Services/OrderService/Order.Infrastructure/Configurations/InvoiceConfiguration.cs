using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Infrastructure.Configurations
{
    public class InvoiceConfiguration : BaseIntEntityConfiguration<Invoice>
    {
        public override void Configure(EntityTypeBuilder<Invoice> builder)
        {
            base.Configure(builder);
            builder.ToTable("Invoices");

            builder.Property(i => i.InvoiceNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            builder
            .Property(c => c.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (InvoiceStatus)Enum.Parse(typeof(InvoiceStatus), status)
            )
            .HasDefaultValue(InvoiceStatus.Pending)
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

            builder.Property(i => i.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(i => i.SubTotal)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(i => i.DiscountAmount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(i => i.DeliveryFee)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(i => i.FullName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(i => i.City)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(i => i.AddressLine1)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(i => i.AddressLine2)
                   .HasMaxLength(250);

            builder.Property(i => i.PostalCode)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(i => i.Country)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(i => i.Phone)
                   .IsRequired()
                   .HasMaxLength(20);

            // Relationships
            builder.HasOne(i => i.Order)
                   .WithOne(o => o.Invoice)
                   .HasForeignKey<Invoice>(i => i.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Transactions)
                   .WithOne(t => t.Invoice)
                   .HasForeignKey(t => t.InvoiceId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    } 
}
