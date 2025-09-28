using Contracts.Domains;
using System.ComponentModel.DataAnnotations;

namespace Resource.Domain.Entities
{
    public class Kit : EntityAuditBase<int>
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TotalComponents { get; set; } = 0;


        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<Component> Components { get; set; } = new List<Component>();
        public virtual ICollection<KitImage> KitImages { get; set; } = new List<KitImage>();
    }
}
