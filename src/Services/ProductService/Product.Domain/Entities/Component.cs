using Contracts.Domains;

namespace Product.Domain.Entities
{
    public class Component : EntityBase<int>
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Quantity { get; set; } = 0;

        public int KitId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsMainComponent { get; set; } = false;


        public virtual KitProduct Kit { get; set; } = null!;
    }
}
