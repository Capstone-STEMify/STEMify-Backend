using Contracts.Domains;

namespace Classroom.Domain.Entities
{
    public class Student : EntityBase<Guid>
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public string? StudentImageUrl { get; set; }

        // Navigation properties
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
