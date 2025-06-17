using Classroom.Domain.Enums;
using Contracts.Domains;

namespace Classroom.Domain.Entities
{
    public class Enrollment : EntityBase<int>
    {
        public Guid StudentId { get; set; }
        public int ClassroomId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

        // Navigation properties
        public virtual Classroom Classroom { get; set; } = null!;
        public virtual Student Student { get; set; } = null!;
    }
}
