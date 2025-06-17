namespace Classroom.Application.Models.EnrollmentModels
{
    public class EnrollmentModel
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int ClassroomId { get; set; }
        public string ClassroomName { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string Status { get; set; }

    }
}
