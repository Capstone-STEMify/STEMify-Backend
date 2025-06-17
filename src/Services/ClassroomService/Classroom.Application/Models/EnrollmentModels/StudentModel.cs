namespace Classroom.Application.Models.EnrollmentModels
{
    public class StudentModel
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public string? StudentImageUrl { get; set; }
    }
}
