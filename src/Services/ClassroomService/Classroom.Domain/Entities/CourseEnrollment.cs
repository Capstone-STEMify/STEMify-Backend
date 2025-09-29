using Contracts.Domains;
using Shared.Enums;

namespace Classroom.Domain.Entities
{
    public class CourseEnrollment : EntityBase<int>
    {
        public Guid StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.InProgress;
        public int? FinalScore { get; set; }

        public virtual Certificate? Certificate { get; set; }
        public virtual ICollection<StudentLessonProgress> LessonProgress { get; set; } = [];
    }
}
