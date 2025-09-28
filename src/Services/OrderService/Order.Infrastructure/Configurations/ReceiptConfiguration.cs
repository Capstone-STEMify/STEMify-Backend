using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configurations
{
    public class ReceiptConfiguration : BaseIntEntityConfiguration<Receipt>
    {
        public override void Configure(EntityTypeBuilder<Receipt> builder)
        {
            base.Configure(builder);
            builder.ToTable("Receipts");

            builder.Property(r => r.ReceiptNumber)
                   .IsRequired()
                   .HasMaxLength(50);
            builder.Property(t => t.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.HasOne(r => r.Transaction)
                   .WithOne(t => t.Receipt)
                   .HasForeignKey<Receipt>(r => r.TransactionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    } 
}
