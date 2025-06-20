using System.ComponentModel.DataAnnotations;
using Contracts.Domains;
using Resource.Domain.Enums;

namespace Resource.Domain.Entities
{
    public class Course : EntityAuditBase<int>
    {
        [StringLength(255)]
        [Required]
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Slug { get; set; }

        [Required]
        public string Description { get; set; }
        public int NumberOfSection { get; set; } = 0;
        public int Duration { get; set; } = 0;
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
        public int DownloadCount { get; set; } = 0;
        public bool IsPublic { get; set; } = false;
        [Required]
        public string CreatedByUserId { get; set; }

        // Navigation properties
        public virtual ICollection<CourseSkill> CourseSkills { get; set; }
        public virtual ICollection<CourseCategory> CourseCategories { get; set; }
        public virtual ICollection<CourseStandard> CourseStandards { get; set; }
        public virtual ICollection<CourseAgeRange> CourseAgeRanges { get; set; }
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
