using Contracts.Domains;

namespace Order.Domain.Entities
{
    public class SubscriptionOrderCurriculum : EntityBase<int>
    {
        public int OrganizationSubscriptionOrderId { get; set; }
        public int CurriculumId { get; set; }

        // snapshot resource ID
        public int[] CourseIds { get; set; } = [];
        public string[] EmulatorModelIds { get; set; } = [];

        // Navigation properties
        public OrganizationSubscriptionOrder OrganizationSubscriptionOrder { get; set; }
    }
}
