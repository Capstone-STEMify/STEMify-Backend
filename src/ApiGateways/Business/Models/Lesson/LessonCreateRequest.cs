using Microsoft.AspNetCore.Http;

namespace Business.Models.Lesson
{
    public class LessonCreateRequest
    {
        public string Title { get; set; }
        public IFormFile? Image { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int OrderIndex { get; set; }
        public string CreatedByUserId { get; set; }
        public int CourseId { get; set; }
    }
}
