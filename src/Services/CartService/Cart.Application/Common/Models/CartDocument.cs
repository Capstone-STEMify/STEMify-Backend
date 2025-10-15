namespace Cart.Application.Common.Models
{
    public class CartDocument
    {
        public int? CartId { get; set; }
        public string? UserId { get; set; }

        public List<CartItemDocument> Items { get; set; } = new List<CartItemDocument>();

        // Optional rule/discount linkage; pricing is computed elsewhere (Order/Orchestrator)
        public string? RuleId { get; set; }

        public long UpdatedAtUnix { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}


