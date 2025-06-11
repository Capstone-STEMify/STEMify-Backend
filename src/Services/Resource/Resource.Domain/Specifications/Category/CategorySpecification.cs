using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;

namespace Resource.Domain.Specifications.Category
{
    public class CategorySpecification : BaseSpecification<Entities.Category>
    {
        public CategorySpecification(CategoryParams CategoryParams, bool applyPaging = true)
            : base(x =>
                (string.IsNullOrEmpty(CategoryParams.Search) ||
                 x.CategoryName.ToLower().Contains(CategoryParams.Search)) &&
                 x.Slug.ToLower().Contains(CategoryParams.Search)
            )
        {
            AddThenInclude(q => q.Include(a => a.CourseCategories).ThenInclude(ca => ca.Course));

            if (applyPaging)
            {
                ApplyPaging(CategoryParams.PageSize * (CategoryParams.PageNumber - 1), CategoryParams.PageSize);
            }

            if (!string.IsNullOrEmpty(CategoryParams.OrderBy))
            {
                switch (CategoryParams.OrderBy.ToLower())
                {
                    case "name":
                        AddOrderBy(x => x.CategoryName);
                        break;
                    case "name_desc":
                        AddOrderByDescending(x => x.CategoryName);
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

        public CategorySpecification(int id)
            : base(x => x.Id == id)
        {
            AddThenInclude(q => q.Include(a => a.CourseCategories).ThenInclude(ca => ca.Course));
        }
    }
}