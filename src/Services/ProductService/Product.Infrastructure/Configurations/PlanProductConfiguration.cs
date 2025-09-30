using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Enums;

namespace Product.Infrastructure.Configurations
{
    public class PlanProductConfiguration : IEntityTypeConfiguration<Domain.Entities.PlanProduct>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.PlanProduct> builder)
        {
            builder.ToTable("PlanProducts");

            builder.Property(p => p.MinSeats)
               .IsRequired();
            builder.Property(p => p.MaxSeats)
               .IsRequired();

            builder.Property(p => p.PricePerSeat)
               .HasColumnType("decimal(10,2)")
               .IsRequired();

            builder
            .Property(c => c.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (PlanProductStatus)Enum.Parse(typeof(PlanProductStatus), status)
            )
            .HasDefaultValue(PlanProductStatus.Draft)
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

            builder
            .Property(c => c.BillingCycle)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (BillingCycle)Enum.Parse(typeof(BillingCycle), status)
            )
            .HasDefaultValue(BillingCycle.Monthly)
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

            builder
            .Property(c => c.AudienceType)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                status => (AudienceType)Enum.Parse(typeof(AudienceType), status)
            )
            .HasDefaultValue(AudienceType.Individual)
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");

            builder.Property(p => p.AutoRenew)
               .HasDefaultValue(true);

            builder.Property(p => p.HasFreeTrial)
               .HasDefaultValue(false);
            builder.Property(p => p.TrialPeriodInDays)
               .IsRequired(false);
        }
    }
}
