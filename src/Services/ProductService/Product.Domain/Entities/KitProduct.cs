
using Product.Domain.Enums;

namespace Product.Domain.Entities
{
    public class KitProduct : Product
    {
        public int KitId { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public decimal Weight { get; set; }
        public string Dimensions { get; set; } = string.Empty;
        public bool IsPreOrder { get; set; } = false;
        public KitProductStatus Status { get; set; } = KitProductStatus.Draft;
    }
}
