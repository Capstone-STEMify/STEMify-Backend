using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations
{
    public class AnnoucementConfiguration : BaseEntityConfiguration<Annoucement>
    {
        public override void Configure(EntityTypeBuilder<Annoucement> builder)
        {
            // Apply base entity rules
            base.Configure(builder);

            // Table mapping
            builder.ToTable("Annoucement");

            builder.Property(sc => sc.Title)
                .IsRequired()
                .HasColumnType("varchar(200)")
                .HasMaxLength(200);

            builder.Property(sc => sc.Content)
               .IsRequired()
               .HasColumnType("varchar(2000)")
               .HasMaxLength(2000);

            builder.Property(sc => sc.FileUrl)
               .HasColumnType("varchar(200)")
               .HasMaxLength(200);
        }
    }
}
