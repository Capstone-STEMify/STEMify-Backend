namespace Classroom.Domain.Entities
{
    public class Student : User
    {
        // Navigation properties
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
