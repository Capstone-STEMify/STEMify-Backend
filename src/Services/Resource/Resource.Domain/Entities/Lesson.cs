using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Contracts.Domains;
using Resource.Domain.Enums;

namespace Resource.Domain.Entities
{
    public class Lesson : EntityAuditBase<int>
    {
        [Required]
        public string Title { get; set; }
        public string ImageUrl { get; set; }

        [Required]
        public string Description { get; set; }
        public int Duration { get; set; } = 0;

        [Required]
        public int OrderIndex { get; set; }
        public LessonStatus Status { get; set; } = LessonStatus.Draft;

        [Required]
        public string CreatedByUserId { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }

        // Navigation properties
        public virtual ICollection<Section> Sections { get; set; }
        public virtual Course Course { get; set; }
    }
}
