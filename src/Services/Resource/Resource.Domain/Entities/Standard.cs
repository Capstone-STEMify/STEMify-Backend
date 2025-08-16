using System.ComponentModel.DataAnnotations;
using Contracts.Domains;

namespace Resource.Domain.Entities
{
    public class Standard : EntityBase<int>
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public virtual ICollection<LessonStandard> LessonStandards { get; set; }
    }
}
