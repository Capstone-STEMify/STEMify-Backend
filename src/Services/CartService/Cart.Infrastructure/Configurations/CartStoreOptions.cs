namespace Cart.Infrastructure.Configurations
{
    public class CartStoreOptions
    {
        public string Prefix { get; set; } = "cart:";

        public int TtlSeconds { get; set; } = 7 * 24 * 60 * 60; // 7 days

        public int MaxLines { get; set; } = 100;
    }
}


