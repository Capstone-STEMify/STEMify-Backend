using Classroom.Application.Models.EnrollmentModels;

namespace Classroom.Application.Models.ClassroomModels
{
    public class ClassroomModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid TeacherId { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public string Status { get; set; } = string.Empty;
        public int NumberOfStudents => Students.Count();
        public IEnumerable<CourseModel> Courses { get; set; } = [];
        public IEnumerable<StudentModel> Students { get; set; } = [];
    }
}
