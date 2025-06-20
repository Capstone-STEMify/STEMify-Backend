using Shared.Enums;

namespace Business.Models.Lesson
{
    public class LessonUpdateRequest
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public LessonStatus Status { get; set; }
    }
}
