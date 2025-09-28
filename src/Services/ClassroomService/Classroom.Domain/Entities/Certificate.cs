using Classroom.Domain.Enums;
using Contracts.Domains;
using System.ComponentModel.DataAnnotations;

namespace Classroom.Domain.Entities
{
    public class Certificate : EntityBase<int>
    {
        [Required]
        public Guid UserId { get; set; }

        public int? EnrollmentId { get; set; }

        public int? CurriculumId { get; set; }

        [Required]
        public CertificateType CertificateType { get; set; }

        [Required]
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string VerificationCode { get; set; } = string.Empty;

        // Navigation
        public CourseEnrollment? CourseEnrollment { get; set; }
        public CurriculumEnrollment? CurriculumEnrollment { get; set; }
    }
}
