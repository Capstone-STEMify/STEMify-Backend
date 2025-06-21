namespace Classroom.Domain.Entities
{
    public class Teacher : User
    {
        // Navigation properties
        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    }
}
