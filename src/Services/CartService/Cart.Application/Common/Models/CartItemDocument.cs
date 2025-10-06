namespace Cart.Application.Common.Models
{
    public class CartItemDocument
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        // Serialized options (e.g., variant, attributes). Keep lean to merge on identity.
        public string? OptionsKey { get; set; }
    }
}


