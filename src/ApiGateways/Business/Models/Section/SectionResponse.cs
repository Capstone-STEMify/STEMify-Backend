namespace Business.Models.Section
{
    public class SectionResponse
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public string Status { get; set; }
        public int LessonId { get; set; }

        public IEnumerable<int> QuizIds { get; set; } = [];
        public IEnumerable<int> ContentIds { get; set; } = [];
    }
}
