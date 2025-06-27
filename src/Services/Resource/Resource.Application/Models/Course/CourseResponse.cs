using Resource.Domain.Enums;

namespace Resource.Application.Models.Course
{
    public class CourseResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public int NumberOfSection { get; set; }
        public int Duration { get; set; }
        public CourseStatus Status { get; set; }
        public int DownloadCount { get; set; }
        public bool IsPublic { get; set; }
        public string CreatedByUserId { get; set; }
        public int AgeRangeId { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }
        public string AgeRangeLabel { get; set; }

        public List<string> CategoryNames { get; set; } = new List<string>();
        public List<string> SkillNames { get; set; } = new List<string>();
        public List<string> StandardNames { get; set; } = new List<string>();
        public List<int> LessonIds { get; set; } = new List<int>();
    }
}
