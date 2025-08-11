using Microsoft.AspNetCore.Http;
using Shared.Enums;

namespace Business.Models.Course
{
    public class CourseUpdateRequest
    {
        public string? Title { get; set; }
        public IFormFile? Image { get; set; }
        public string? Slug { get; set; }
        public string? Description { get; set; }
        public int? AgeRangeId { get; set; }
        public List<int> SkillIds { get; set; } = new List<int>();
        public List<int> CategoryIds { get; set; } = new List<int>();
        public List<int> StandardIds { get; set; } = new List<int>();
        public CourseStatus? Status { get; set; }
        public List<int>? OrderedLessonIds { get; set; }
    }
}
