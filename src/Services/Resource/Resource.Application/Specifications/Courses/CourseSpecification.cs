using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Courses
{
    public class CourseByIdSpecification : Specification<Course>
    {
        public CourseByIdSpecification(int id)
        {
            Query
                .Where(c => c.Id == id)
                .Include(c => c.AgeRange)
                .Include(c => c.CourseSkills)
                    .ThenInclude(c => c.Skill)
                .Include(c => c.CourseCategories)
                    .ThenInclude(c => c.Category)
                .Include(c => c.Lessons)
                .Include(c => c.CourseStandards)
                    .ThenInclude(c => c.Standard);
        }
    }

    public class CourseWithIncludesSpecification : Specification<Course>
    {
        public CourseWithIncludesSpecification()
        {
            Query
                .Include(c => c.AgeRange)
                .Include(c => c.CourseSkills)
                    .ThenInclude(c => c.Skill)
                .Include(c => c.CourseCategories)
                    .ThenInclude(c => c.Category)
                .Include(c => c.Lessons)
                .Include(c => c.CourseStandards)
                    .ThenInclude(c => c.Standard);
        }
    }
}
