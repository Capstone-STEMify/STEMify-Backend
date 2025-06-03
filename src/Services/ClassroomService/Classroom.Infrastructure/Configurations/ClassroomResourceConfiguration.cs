using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations
{
    public class ClassroomResourceConfiguration : BaseEntityConfiguration<ClassroomResource>
    {
        public override void Configure(EntityTypeBuilder<ClassroomResource> builder)
        {
            // Apply base entity rules
            base.Configure(builder);

            // Table mapping
            builder.ToTable("ClassroomResource");
        }
    }
}
