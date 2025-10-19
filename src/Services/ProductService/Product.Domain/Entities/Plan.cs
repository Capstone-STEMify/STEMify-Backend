using Contracts.Domains;

namespace Product.Domain.Entities
{
    public class Plan : EntityAuditBase<int>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AccessSupportDetail { get; set; }
        public int CurriculumCount { get; set; } = 0;
        public int MaxStudentSeats { get; set; } = 0;
        public int MinStudentSeats { get; set; } = 0;

        // Navigation Properties
        public ICollection<PlanCurriculum> PlanCurriculums { get; set; } = new List<PlanCurriculum>();
        public ICollection<PlanBillingCycle> PlanBillingCycles { get; set; } = new List<PlanBillingCycle>();
    }
}
