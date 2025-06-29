using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Lessons
{
    public class LessonByIdSpecification : Specification<Lesson>
    {
        public LessonByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.Sections)
                .Include(c => c.Course)
                    .ThenInclude(c => c.AgeRange)
                .Include(c => c.Course)
                    .ThenInclude(c => c.CourseSkills)
                        .ThenInclude(c => c.Skill)
                .Include(c => c.Course)
                    .ThenInclude(c => c.CourseCategories)
                        .ThenInclude(c => c.Category)
                .Include(c => c.Course)
                    .ThenInclude(c => c.CourseStandards)
                        .ThenInclude(c => c.Standard)
            ;
        }
    }

    public class LessonWithIncludesSpecification : Specification<Lesson>
    {
        public LessonWithIncludesSpecification()
        {
            Query.Include(c => c.Sections)
                .Include(c => c.Course)
                    .ThenInclude(c => c.AgeRange)
                .Include(c => c.Course)
                    .ThenInclude(c => c.CourseSkills)
                        .ThenInclude(c => c.Skill)
                .Include(c => c.Course)
                    .ThenInclude(c => c.CourseCategories)
                        .ThenInclude(c => c.Category)
                .Include(c => c.Course)
                    .ThenInclude(c => c.CourseStandards)
                        .ThenInclude(c => c.Standard)
            ;
        }
    }
}
