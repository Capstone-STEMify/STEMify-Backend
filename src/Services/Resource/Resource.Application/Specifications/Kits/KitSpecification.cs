using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Kits
{
    public class KitByIdSpecification : Specification<Kit>
    {
        public KitByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id).Include(c => c.KitImages).Include(c => c.Components);
        }
    }

    public class KitWithIncludesSpecification : Specification<Kit>
    {
        public KitWithIncludesSpecification()
        {
            Query.Include(x => x.KitImages);
        }
    }
}
