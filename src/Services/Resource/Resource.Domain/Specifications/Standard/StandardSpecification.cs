using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;

namespace Resource.Domain.Specifications.Standard
{
    public class StandardSpecification : BaseSpecification<Entities.Standard>
    {
        public StandardSpecification(StandardParams StandardParams, bool applyPaging = true)
            : base(x =>
                (string.IsNullOrEmpty(StandardParams.Search) ||
                 x.StandardName.ToLower().Contains(StandardParams.Search))
            )
        {
            AddThenInclude(q => q.Include(a => a.CourseStandards).ThenInclude(ca => ca.Course));

            if (applyPaging)
            {
                ApplyPaging(StandardParams.PageSize * (StandardParams.PageNumber - 1), StandardParams.PageSize);
            }

            if (!string.IsNullOrEmpty(StandardParams.OrderBy))
            {
                switch (StandardParams.OrderBy.ToLower())
                {
                    case "name":
                        AddOrderBy(x => x.StandardName);
                        break;
                    case "name_desc":
                        AddOrderByDescending(x => x.StandardName);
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

        public StandardSpecification(int id)
            : base(x => x.Id == id)
        {
            AddThenInclude(q => q.Include(a => a.CourseStandards).ThenInclude(ca => ca.Course));
        }
    }
}