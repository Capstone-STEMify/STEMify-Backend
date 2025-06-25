using System.ComponentModel.DataAnnotations;
using Contracts.Domains;

namespace Resource.Domain.Entities
{
    public class Category : EntityBase<int>
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }
        public string Slug { get; set; }

        public virtual ICollection<CourseCategory> CourseCategories { get; set; }
    }
}
