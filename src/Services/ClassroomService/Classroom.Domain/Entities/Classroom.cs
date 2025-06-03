using Classroom.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;


namespace Classroom.Domain.Entities
{
    public class Classroom : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int TeacherId { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; } 
        public ClassroomStatus Status { get; set; } = ClassroomStatus.Active;

        [NotMapped]
        public int NumberOfStudents => Enrollments?.Count ?? 0;

        // Navigation properties
        public virtual IReadOnlyList<ClassroomResource> Resources { get; set; } = [];
        public virtual IReadOnlyList<Enrollment> Enrollments { get; set; } = [];
        public virtual IReadOnlyList<Annoucement> Annoucements { get; set; } = [];

    }
}
