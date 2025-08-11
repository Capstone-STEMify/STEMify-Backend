namespace Business.Models.StudentProgress
{
    public class UpdateStudentProgressRequest
    {
        public int LessonId { get; set; }
        public int? SectionId { get; set; }
    }
}
