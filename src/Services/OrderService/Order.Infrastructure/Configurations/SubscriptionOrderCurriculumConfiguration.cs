using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configurations
{
    public class SubscriptionOrderCurriculumConfiguration : BaseIntEntityConfiguration<SubscriptionOrderCurriculum>
    {
        public override void Configure(EntityTypeBuilder<SubscriptionOrderCurriculum> builder)
        {
            base.Configure(builder);
            builder.ToTable("SubscriptionOrderCurriculums");

            builder.HasOne(x => x.OrganizationSubscriptionOrder)
                   .WithMany(x => x.SubscriptionOrderCurriculums)
                   .HasForeignKey(x => x.OrganizationSubscriptionOrderId);

            builder.Property(e => e.CourseIds)
                   .HasColumnType("integer[]");
            builder.Property(e => e.EmulatorModelIds)
                   .HasColumnType("integer[]");
        }
    }
}
