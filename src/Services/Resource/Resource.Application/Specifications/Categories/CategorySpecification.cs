using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Categories
{
    public class CategoryByIdSpecification : Specification<Category>
    {
        public CategoryByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.CourseCategories);
        }
    }
    public class CategoryWithIncludesSpecification : Specification<Category>
    {
        public CategoryWithIncludesSpecification()
        {
            Query.Include(x => x.CourseCategories);
        }
    }
}