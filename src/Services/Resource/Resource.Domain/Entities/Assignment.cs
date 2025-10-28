using Contracts.Domains;

namespace Resource.Domain.Entities
{
    public class Assignment : EntityBase<int>
    {
        public int SectionId { get; set; }
        public decimal TotalScore { get; set; } = 100;
        public decimal PassingScore { get; set; } = 80;
        public int? DurationDays { get; set; }

        // Navigation properties
        public virtual Section Section { get; set; }
        public virtual ICollection<AssignmentQuestion> AssignmentQuestions { get; set; } = new List<AssignmentQuestion>();
    }
}
