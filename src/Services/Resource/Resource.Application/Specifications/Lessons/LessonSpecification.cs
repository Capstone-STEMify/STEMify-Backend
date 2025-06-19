using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Lessons
{
    public class LessonByIdSpecification : Specification<Lesson>
    {
        public LessonByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.Sections);
        }
    }

    public class LessonWithIncludesSpecification : Specification<Lesson>
    {
        public LessonWithIncludesSpecification()
        {
            Query
                .Include(x => x.Sections);
        }
    }
}