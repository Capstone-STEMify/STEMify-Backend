namespace Business.Models.StudentProgress
{
    public class UpdateStudentProgressRequest
    {
        public int EnrollmentId { get; set; }
        public int LessonId { get; set; }
        public int? SectionId { get; set; }
    }
}
