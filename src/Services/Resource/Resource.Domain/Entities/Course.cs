namespace Resource.Domain.Entities
{
    public class Course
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
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<CourseSkill> CourseSkills { get; set; }
        public virtual ICollection<CourseCategory> CourseCategories { get; set; }
        public virtual ICollection<CourseStandard> CourseStandards { get; set; }
        public virtual ICollection<CourseAgeRange> CourseAgeRanges { get; set; }
    }
}
