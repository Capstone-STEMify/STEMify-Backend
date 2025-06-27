namespace Business.Models.StudentProgress
{
    public class StudentLessonProgressResponse
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string Status { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
