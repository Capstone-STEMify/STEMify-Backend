namespace Business.Models.Lesson
{
    public class LessonCreateRequest
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public string CreatedByUserId { get; set; }
        public int CourseId { get; set; }
    }
}
