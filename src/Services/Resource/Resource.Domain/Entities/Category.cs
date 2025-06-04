using Contracts.Domains;
using System.ComponentModel.DataAnnotations;

namespace Resource.Domain.Entities
{
    public class Category : EntityBase<int>
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }
        public string Slug { get; set; }
        public int? SectionId { get; set; }

        public virtual ICollection<CourseCategory> CourseCategories { get; set; }
    }
}
