using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Classroom.Infrastructure.Configurations
{
    public class EnrollmentConfiguration : BaseEntityConfiguration<Enrollment>
    {
        public override void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            // Apply base entity rules
            base.Configure(builder);

            // Table mapping
            builder.ToTable("Enrollment");

            builder.Property(c => c.Status)
                    .HasConversion(
                    c => c.ToString(),
                    c => (EnrollmentStatus)Enum.Parse(typeof(EnrollmentStatus), c))
                    .HasColumnType("varchar(50)");
        }
    }
}
