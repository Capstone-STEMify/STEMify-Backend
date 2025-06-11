using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Resource.Domain.Entities;

namespace Resource.Domain.Specifications.AgeRange
{
    public class AgeRangeSpecification : BaseSpecification<Entities.AgeRange>
    {
        public AgeRangeSpecification(AgeRangeParams ageRangeParams, bool applyPaging = true)
            : base(x =>
                (string.IsNullOrEmpty(ageRangeParams.Search) ||
                 x.AgeRangeLabel.ToLower().Contains(ageRangeParams.Search)) &&
                (!ageRangeParams.Age.HasValue || (x.MinAge <= ageRangeParams.Age && x.MaxAge >= ageRangeParams.Age))
            )
        {
            AddThenInclude(q => q.Include(a => a.CourseAgeRanges).ThenInclude(ca => ca.Course));

            if (applyPaging)
            {
                ApplyPaging(ageRangeParams.PageSize * (ageRangeParams.PageNumber - 1), ageRangeParams.PageSize);
            }

            if (!string.IsNullOrEmpty(ageRangeParams.OrderBy))
            {
                switch (ageRangeParams.OrderBy.ToLower())
                {
                    case "minage":
                        AddOrderBy(x => x.MinAge);
                        break;
                    case "minage_desc":
                        AddOrderByDescending(x => x.MinAge);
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

        public AgeRangeSpecification(int id)
            : base(x => x.Id == id)
        {
            AddThenInclude(q => q.Include(a => a.CourseAgeRanges).ThenInclude(ca => ca.Course));
        }
    }
}