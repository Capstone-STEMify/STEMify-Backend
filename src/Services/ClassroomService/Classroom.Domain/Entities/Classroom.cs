using Classroom.Domain.Enums;
using Contracts.Domains;
using System.ComponentModel.DataAnnotations.Schema;


namespace Classroom.Domain.Entities
{
    public class Classroom : EntityBase<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid TeacherId { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public ClassroomStatus Status { get; set; } = ClassroomStatus.Active;

        [NotMapped]
        public int NumberOfStudents => Enrollments?.Count ?? 0;

        // Navigation properties
        public virtual ICollection<ClassroomResource> Resources { get; set; } = [];
        public virtual ICollection<Enrollment> Enrollments { get; set; } = [];
        public virtual ICollection<Annoucement> Annoucements { get; set; } = [];
        public virtual Teacher Teacher { get; set; } = null!;   

    }
}
