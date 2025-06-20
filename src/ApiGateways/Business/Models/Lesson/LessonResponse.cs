namespace Business.Models.Lesson
{
    public class LessonResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public string Status { get; set; }
        public string CreatedByUserId { get; set; }
        public int CourseId { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }

        public IEnumerable<int> SectionIds { get; set; } = [];
    }
}
