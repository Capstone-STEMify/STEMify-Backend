using Contracts.Domains;

namespace Order.Domain.Entities
{
    public class SubscriptionOrderCurriculum : EntityBase<int>
    {
        public int OrganizationSubscriptionOrderId { get; set; }
        public int CurriculumId { get; set; }

        // Navigation properties
        public OrganizationSubscriptionOrder OrganizationSubscriptionOrder { get; set; }
    }
}
