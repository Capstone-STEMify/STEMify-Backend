using Product.Domain.Enums;

namespace Product.Domain.Entities
{
    public class PlanProduct : Product
    {
        public int MinSeats { get; set; }
        public int MaxSeats { get; set; }
        public decimal PricePerSeat { get; set; }
        public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;
        public bool AutoRenew { get; set; } = true;
        public bool HasFreeTrial { get; set; } = false;
        public int? TrialPeriodInDays { get; set; }
        public PlanProductStatus Status { get; set; } = PlanProductStatus.Draft;
        public AudienceType AudienceType { get; set; } = AudienceType.Individual;

    }
}
