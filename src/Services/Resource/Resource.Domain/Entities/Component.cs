using Contracts.Domains;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Resource.Domain.Entities
{
    public class Component : EntityBase<int>
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Quantity { get; set; } = 0;

        [ForeignKey("Kit")]
        public int KitId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsMainComponent { get; set; } = false;


        public virtual Kit Kit { get; set; } = new Kit();
    }
}
