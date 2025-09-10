using Contracts.Domains;
using System.ComponentModel.DataAnnotations;

namespace Resource.Domain.Entities
{
    public class Kit : EntityBase<int>
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public virtual ICollection<CurriculumKit> CurriculumKits { get; set; } = new List<CurriculumKit>();
        public virtual ICollection<KitImage> KitImages { get; set; } = new List<KitImage>();
    }
}
