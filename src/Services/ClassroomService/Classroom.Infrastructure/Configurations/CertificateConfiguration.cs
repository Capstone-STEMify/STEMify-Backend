using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Classroom.Infrastructure.Configurations
{
    /// <summary>
    /// Entity configuration for Certificate entity
    /// Defines certificate rules and constraints
    /// </summary>
    public class CertificateConfiguration : BaseIntEntityConfiguration<Certificate>
    {
        public override void Configure(EntityTypeBuilder<Certificate> builder)
        {
            base.Configure(builder);

            builder.ToTable("Certificates");

            builder.Property(c => c.UserId)
                .IsRequired();

            builder.Property(c => c.CertificateType)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(c => c.IssueDate)
                .IsRequired();

            builder.Property(c => c.VerificationCode)
                .IsRequired();

            builder.HasIndex(c => c.VerificationCode)
                .IsUnique();

            // CourseEnrollment 1–1
            builder.HasOne(c => c.CourseEnrollment)
                .WithOne(e => e.Certificate)
                .HasForeignKey<Certificate>(c => c.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // CurriculumEnrollment 1–N
            builder.HasOne(c => c.CurriculumEnrollment)
                .WithMany(e => e.Certificates)
                .HasForeignKey(c => c.CurriculumId)
                .OnDelete(DeleteBehavior.Restrict);

            // Check constraint to enforce business rules:
            //builder.HasCheckConstraint("CK_Certificate_CourseCurriculum",
            //    "([CertificateType] = 'Course' AND [EnrollmentId] IS NOT NULL AND [CurriculumId] IS NULL) " +
            //    "OR ([CertificateType] = 'Curriculum' AND [EnrollmentId] IS NULL AND [CurriculumId] IS NOT NULL)");
        }
    }
}
