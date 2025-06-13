using Ardalis.Specification;
using Resource.Domain.Entities;
using System.Linq.Expressions;

namespace Resource.Application.Specifications.Courses
{
    public class CourseByIdSpecification : Specification<Course>
    {
        public CourseByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.CourseAgeRanges)
                .Include(c => c.CourseSkills)
                .Include(c => c.CourseCategories)
                .Include(c => c.CourseStandards);
        }
    }
    public class CourseWithIncludesSpecification : Specification<Course>
    {
        public CourseWithIncludesSpecification()
        {
            Query
                .Include(x => x.CourseSkills)
                .Include(x => x.CourseCategories)
                .Include(x => x.CourseStandards)
                .Include(x => x.CourseAgeRanges);
        }
    }
}