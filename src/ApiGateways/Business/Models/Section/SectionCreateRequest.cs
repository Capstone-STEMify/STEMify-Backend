namespace Business.Models.Section
{
    public class SectionCreateRequest
    {
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public int LessonId { get; set; }
    }
}
