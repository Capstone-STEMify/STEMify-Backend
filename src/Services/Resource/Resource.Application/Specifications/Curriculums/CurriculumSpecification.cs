using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Curriculums
{
    public class CurriculumByIdSpecification : Specification<Curriculum>
    {
        public CurriculumByIdSpecification(int id)
        {
            Query
                .Where(c => c.Id == id)
                .Include(c => c.ProgramLearningOutcomes)
                .Include(c => c.CurriculumKits)
                .Include(c => c.CurriculumCourses)
                    .ThenInclude(cc => cc.Course);
        }
    }

    public class CurriculumWithIncludesSpecification : Specification<Curriculum>
    {
        public CurriculumWithIncludesSpecification()
        {
            Query
                .Include(c => c.ProgramLearningOutcomes)
                .Include(c => c.CurriculumKits)
                .Include(c => c.CurriculumCourses)
                    .ThenInclude(cc => cc.Course);
        }
    }
}
