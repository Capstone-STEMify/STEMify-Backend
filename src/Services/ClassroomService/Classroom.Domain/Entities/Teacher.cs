using Contracts.Domains;

namespace Classroom.Domain.Entities
{
    public class Teacher : EntityBase<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        // navigation properties
        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    }
}
