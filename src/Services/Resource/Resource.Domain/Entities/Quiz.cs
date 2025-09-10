using Contracts.Domains;
using Resource.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Resource.Domain.Entities
{
    public class Quiz : EntityAuditBase<int>
    {
        [Required]
        public string Title { get; set; }
        public double TotalMarks { get; set; } = 100;
        public double PassingMarks { get; set; } = 80;
        public int Duration { get; set; }

        [Required]
        public string CreatedByUserId { get; set; }
        public QuizStatus Status { get; set; } = QuizStatus.Draft;

        [ForeignKey("Section")]
        public int SectionId { get; set; }

        // Navigation properties
        public virtual Section Section { get; set; }
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
