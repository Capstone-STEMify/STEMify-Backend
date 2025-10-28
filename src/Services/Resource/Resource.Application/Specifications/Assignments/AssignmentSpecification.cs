using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Assignments
{
    public class AssignmentByIdSpecification : Specification<Assignment>
    {
        public AssignmentByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id).Include(c => c.AssignmentQuestions);
        }
    }

    public class AssignmentWithIncludesSpecification : Specification<Assignment>
    {
        public AssignmentWithIncludesSpecification()
        {
            Query.Include(x => x.AssignmentQuestions);
        }
    }
}
