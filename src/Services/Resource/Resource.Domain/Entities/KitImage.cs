using Contracts.Domains;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Resource.Domain.Entities
{
    public class KitImage : EntityBase<int>
    {
        [ForeignKey("Kit")]
        public int KitId { get; set; }
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        [Required]
        public string AltText { get; set; } = string.Empty;

        public virtual Kit Kit { get; set; }
    }
}
