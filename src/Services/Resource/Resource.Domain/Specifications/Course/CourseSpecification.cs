using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Resource.Domain.Enums;
using Shared.SeedWork;

namespace Resource.Domain.Specifications.Course
{
    public class CourseSpecification : BaseSpecification<Entities.Course>
    {
        public CourseSpecification(CourseParams courseParams, bool applyPaging = true, bool isAdmin = false)
            : base(x =>
                (string.IsNullOrEmpty(courseParams.Search)
                    || x.Title.ToLower().Contains(courseParams.Search)
                    || x.Description.ToLower().Contains(courseParams.Search)) &&
                (string.IsNullOrEmpty(courseParams.CreatedByUserId) || x.CreatedByUserId == courseParams.CreatedByUserId) &&
                (ParseStatus(courseParams.Status) == null ? x.Status != CourseStatus.Deleted : x.Status == ParseStatus(courseParams.Status)) &&
                (isAdmin || x.Status != CourseStatus.Deleted)
            )
        {
            AddThenInclude(q => q.Include(x => x.CourseSkills).ThenInclude(a => a.Skill));
            AddThenInclude(q => q.Include(x => x.CourseAgeRanges).ThenInclude(a => a.AgeRange));
            AddThenInclude(q => q.Include(x => x.CourseCategories).ThenInclude(u => u.Category));
            AddThenInclude(q => q.Include(x => x.CourseStandards).ThenInclude(u => u.Standard));

            if (applyPaging)
            {
                ApplyPaging(courseParams.PageSize * (courseParams.PageNumber - 1), courseParams.PageSize);
            }

            if (!string.IsNullOrEmpty(courseParams.OrderBy))
            {
                switch (courseParams.OrderBy)
                {
                    case SortOptions.DateAsc:
                        AddOrderBy(x => x.CreatedDate);
                        break;
                    case SortOptions.DateDesc:
                        AddOrderByDescending(x => x.CreatedDate);
                        break;
                    default:
                        AddOrderByDescending(x => x.CreatedDate);
                        break;
                }
            }
        }

        public CourseSpecification(int id)
            : base(x => x.Id == id)
        {
            AddThenInclude(q => q.Include(x => x.CourseSkills).ThenInclude(a => a.Skill));
            AddThenInclude(q => q.Include(x => x.CourseAgeRanges).ThenInclude(a => a.AgeRange));
            AddThenInclude(q => q.Include(x => x.CourseCategories).ThenInclude(u => u.Category));
            AddThenInclude(q => q.Include(x => x.CourseStandards).ThenInclude(u => u.Standard));
        }

        private static CourseStatus? ParseStatus(string? status)
        {
            if (string.IsNullOrEmpty(status)) return null;
            if (Enum.TryParse<CourseStatus>(status, true, out var result))
                return result;
            return null;
        }
    }
}