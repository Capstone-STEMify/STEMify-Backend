using Microsoft.AspNetCore.Http;
using Shared.Enums;

namespace Business.Models.Lesson
{
    public class LessonUpdateRequest
    {
        public string? Title { get; set; }
        public IFormFile? Image { get; set; }
        public string? Description { get; set; }
        public int? OrderIndex { get; set; }
        public LessonStatus? Status { get; set; }
        public IReadOnlyList<int>? OrderedSectionIds { get; set; }
    }
}
