using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;

namespace Resource.Domain.Specifications.Skill
{
    public class SkillSpecification : BaseSpecification<Entities.Skill>
    {
        public SkillSpecification(SkillParams SkillParams, bool applyPaging = true)
            : base(x =>
                (string.IsNullOrEmpty(SkillParams.Search) ||
                 x.SkillName.ToLower().Contains(SkillParams.Search)) &&
                 x.Description.ToLower().Contains(SkillParams.Search)
            )
        {
            AddThenInclude(q => q.Include(a => a.CourseSkills).ThenInclude(ca => ca.Course));

            if (applyPaging)
            {
                ApplyPaging(SkillParams.PageSize * (SkillParams.PageNumber - 1), SkillParams.PageSize);
            }

            if (!string.IsNullOrEmpty(SkillParams.OrderBy))
            {
                switch (SkillParams.OrderBy.ToLower())
                {
                    case "name":
                        AddOrderBy(x => x.SkillName);
                        break;
                    case "name_desc":
                        AddOrderByDescending(x => x.SkillName);
                        break;
                    default:
                        AddOrderBy(x => x.Id);
                        break;
                }
            }
            else
            {
                AddOrderBy(x => x.Id);
            }
        }

        public SkillSpecification(int id)
            : base(x => x.Id == id)
        {
            AddThenInclude(q => q.Include(a => a.CourseSkills).ThenInclude(ca => ca.Course));
        }
    }
}