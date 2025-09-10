using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.KitImages
{
    public class KitImageByIdSpecification : Specification<KitImage>
    {
        public KitImageByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id).Include(c => c.Kit);
        }
    }

    public class KitImageWithIncludesSpecification : Specification<KitImage>
    {
        public KitImageWithIncludesSpecification()
        {
            Query.Include(x => x.Kit);
        }
    }

    public class KitImagesByKitIdSpecification : Specification<KitImage>
    {
        public KitImagesByKitIdSpecification(int kitId)
        {
            Query.Where(img => img.KitId == kitId);
        }
    }
}
