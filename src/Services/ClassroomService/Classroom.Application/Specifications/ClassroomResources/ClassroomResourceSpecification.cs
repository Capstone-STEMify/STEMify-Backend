using Ardalis.Specification;
using Classroom.Domain.Entities;

namespace Classroom.Application.Specifications.ClassroomResources
{
    public class ClassroomResourceWithIncludesSpecification : Specification<ClassroomResource>
    {
        public ClassroomResourceWithIncludesSpecification()
        {
            Query.Include(cr => cr.Course);
        }
    }
}
