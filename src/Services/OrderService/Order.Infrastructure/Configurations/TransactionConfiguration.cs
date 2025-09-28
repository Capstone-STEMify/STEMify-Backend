using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Infrastructure.Configurations
{
    public class TransactionConfiguration : BaseIntEntityConfiguration<Transaction>
    {
        public override void Configure(EntityTypeBuilder<Transaction> builder)
        {
            base.Configure(builder);
            builder.ToTable("Transactions");

            builder.Property(t => t.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder
           .Property(c => c.Status)
           .IsRequired()
           .HasConversion(
               status => status.ToString(),
               status => (TransactionStatus)Enum.Parse(typeof(TransactionStatus), status)
           )
           .HasDefaultValue(TransactionStatus.Pending)
           .HasMaxLength(50)
           .HasColumnType("varchar(50)");

            builder
           .Property(c => c.PaymentMethod)
           .IsRequired()
           .HasConversion(
               status => status.ToString(),
               status => (PaymentMethod)Enum.Parse(typeof(PaymentMethod), status)
           )
           .HasMaxLength(50)
           .HasColumnType("varchar(50)");

            builder.Property(t => t.ProviderTransactionId)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasOne(t => t.Invoice)
                   .WithMany(i => i.Transactions)
                   .HasForeignKey(t => t.InvoiceId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Receipt)
                   .WithOne(r => r.Transaction)
                   .HasForeignKey<Receipt>(r => r.TransactionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    } 
}
