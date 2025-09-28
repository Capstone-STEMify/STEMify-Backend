using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Components
{
    public class ComponentByIdSpecification : Specification<Component>
    {
        public ComponentByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id).Include(c => c.Kit);
        }
    }

    public class ComponentWithIncludesSpecification : Specification<Component>
    {
        public ComponentWithIncludesSpecification()
        {
            Query.Include(x => x.Kit);
        }
    }

    public class ComponentsByKitIdSpecification : Specification<Component>
    {
        public ComponentsByKitIdSpecification(int kitId)
        {
            Query.Where(img => img.KitId == kitId);
        }
    }
}
