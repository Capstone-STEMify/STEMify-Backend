using Contracts.Domains;
using Product.Domain.Enums;

namespace Product.Domain.Entities
{
    public class Product : EntityAuditBase<int>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; } 
        public Guid CreatedByUserId { get; set; }
        public string Sku { get; set; } = string.Empty;
    }
}
