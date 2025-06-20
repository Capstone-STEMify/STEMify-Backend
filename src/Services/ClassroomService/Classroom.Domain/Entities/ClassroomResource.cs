using Contracts.Domains;

namespace Classroom.Domain.Entities
{
    public class ClassroomResource : EntityBase<int>
    {
        public int ClassroomId { get; set; }
        public int CourseId { get; set; }

        // Navigation properties
        public virtual Classroom Classroom { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}
