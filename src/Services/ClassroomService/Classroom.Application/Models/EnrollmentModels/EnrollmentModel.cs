namespace Classroom.Application.Models.EnrollmentModels
{
    public class EnrollmentModel
    {
        public int Id { get; set; }
        public Guid StudentId { get; set; }
        public int ClassroomId { get; set; }
        public string ClassroomName { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
        public string Status { get; set; }

    }
}
