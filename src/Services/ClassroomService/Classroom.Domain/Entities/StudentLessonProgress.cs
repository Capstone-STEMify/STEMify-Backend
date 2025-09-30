using Contracts.Domains;
using Shared.Enums;

namespace Classroom.Domain.Entities
{
    public class StudentLessonProgress : EntityBase<int>
    {
        public int EnrollmentId { get; set; }
        public int LessonId { get; set; }
        public ProgressStatus Status { get; set; } = ProgressStatus.NotStarted;
        public DateTime? CompletedAt { get; set; }

        /// Navigation properties
        public virtual ICollection<StudentSectionProgress> SectionProgress { get; set; } = [];
        public virtual CourseEnrollment Enrollment { get; set; } = null!;
    }
}
