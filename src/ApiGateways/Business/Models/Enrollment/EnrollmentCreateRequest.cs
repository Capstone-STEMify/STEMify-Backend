namespace Business.Models.Enrollment
{
    public class EnrollmentCreateRequest
    {
        public string StudentId { get; set; } = string.Empty;
        public int ClassroomId { get; set; }
    }
}
