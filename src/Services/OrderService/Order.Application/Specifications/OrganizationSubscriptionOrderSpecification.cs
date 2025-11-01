using Ardalis.Specification;
using Order.Domain.Entities;

namespace Order.Application.Specifications
{
    public class OrganizationSubscriptionOrderByIdSpecification : Specification<OrganizationSubscriptionOrder>
    {
        public OrganizationSubscriptionOrderByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.Organization)
                    .ThenInclude(o => o.OrganizationType)
                .Include(c => c.LicenseAssignments)
                .Include(c => c.SubscriptionOrderCurriculums)
                .Include(c => c.Contract);
        }
    }

    public class OrganizationSubscriptionOrderByOrganizationIdSpecification : Specification<OrganizationSubscriptionOrder>
    {
        public OrganizationSubscriptionOrderByOrganizationIdSpecification(int id)
        {
            Query.Where(c => c.OrganizationId == id)
                .Include(c => c.Organization)
                    .ThenInclude(o => o.OrganizationType)
                .Include(c => c.LicenseAssignments)
                .Include(c => c.SubscriptionOrderCurriculums)
                .Include(c => c.Contract);
        }
    }

    public class OrganizationSubscriptionOrderWithIncludesSpecification : Specification<OrganizationSubscriptionOrder>
    {
        public OrganizationSubscriptionOrderWithIncludesSpecification()
        {
            Query
                .Include(c => c.LicenseAssignments)
                .Include(x => x.Contract);
        }
    }
}
