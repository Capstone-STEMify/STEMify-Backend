namespace Business.Models.Course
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
        public string Status { get; set; }
        public int DownloadCount { get; set; }
        public bool IsPublic { get; set; }
        public string CreatedByUserId { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }

        public IEnumerable<int> AgeRangeIds { get; set; } = [];
        public IEnumerable<int> CategoryIds { get; set; } = [];
        public IEnumerable<int> SkillIds { get; set; } = [];
        public IEnumerable<int> StandardIds { get; set; } = [];
    }
}
