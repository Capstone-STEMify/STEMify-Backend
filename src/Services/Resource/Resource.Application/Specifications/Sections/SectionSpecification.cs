using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Sections
{
    public class SectionByIdSpecification : Specification<Section>
    {
        public SectionByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.Contents)
                .Include(c => c.Quizzes);
        }
    }

    public class SectionWithIncludesSpecification : Specification<Section>
    {
        public SectionWithIncludesSpecification()
        {
            Query
                .Include(c => c.Contents)
                .Include(c => c.Quizzes);
        }
    }
}