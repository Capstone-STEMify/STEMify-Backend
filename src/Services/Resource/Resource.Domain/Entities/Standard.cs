using Contracts.Domains;
using System.ComponentModel.DataAnnotations;

namespace Resource.Domain.Entities
{
    public class Standard : EntityBase<int>
    {
        [Required]
        [StringLength(255)]
        public string StandardName { get; set; }

        public virtual ICollection<CourseStandard> CourseStandards { get; set; }
    }
}
