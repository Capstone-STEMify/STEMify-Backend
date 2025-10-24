using Contracts.Domains;
using Shared.Enums;

namespace Classroom.Domain.Entities
{
    public class StudentSectionProgress : EntityBase<int>
    {
        public int StudentLessonProgressId { get; set; }
        public int SectionId { get; set; }
        public DateTime? CompletedAt { get; set; }
        public ProgressStatus Status { get; set; } = ProgressStatus.NotStarted;

        /// Navigation properties
        public virtual StudentLessonProgress LessonProgress { get; set; } = null!;
        public ICollection<StudentQuiz> StudentQuizzes { get; set; } = [];
    }
}
