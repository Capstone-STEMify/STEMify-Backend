using Ardalis.Specification;
using Resource.Domain.Entities;

namespace Resource.Application.Specifications.Questions
{
    public class QuestionByIdSpecification : Specification<Question>
    {
        public QuestionByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id)
                .Include(c => c.Answers);
        }
    }

    public class QuestionWithIncludesSpecification : Specification<Question>
    {
        public QuestionWithIncludesSpecification()
        {
            Query
                .Include(x => x.Answers);
        }
    }
}