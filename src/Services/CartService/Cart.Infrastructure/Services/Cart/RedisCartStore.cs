using Caching.Cache;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Common.Models;
using Cart.Infrastructure.Configurations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Cart.Infrastructure.Services.Cart
{
    public class RedisCartStore : ICartStore
    {
        private readonly ICacheRedis _cache;
        private readonly ILogger<RedisCartStore> _logger;
        private readonly CartStoreOptions _options;

        public RedisCartStore(
            ICacheRedis cache,
            IOptions<CartStoreOptions> options,
            ILogger<RedisCartStore> logger)
        {
            _cache = cache;
            _logger = logger;
            _options = options.Value;
        }

        public async Task<CartDocument?> GetAsync(string subjectId, CancellationToken cancellationToken)
        {
            var key = BuildKey(subjectId);
            return await _cache.GetAsync<CartDocument>(key);
        }

        public async Task<(CartDocument Cart, string Etag)> PutAsync(
            string subjectId,
            CartDocument cart,
            TimeSpan? ttl,
            CancellationToken cancellationToken)
        {
            var key = BuildKey(subjectId);
            cart.UpdatedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var etag = ComputeEtag(cart);
            await _cache.SetAsync(key, cart, ttl ?? TimeSpan.FromSeconds(_options.TtlSeconds));
            return (cart, etag);
        }

        public async Task<(CartDocument Cart, string Etag)> MergeItemAsync(
            string subjectId,
            CartItemDocument item,
            string? ifMatchEtag,
            CancellationToken cancellationToken)
        {
            var key = BuildKey(subjectId);
            var cart = await _cache.GetAsync<CartDocument>(key) ?? new CartDocument();

            // Merge same ProductId + OptionsKey
            var existing = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId && i.OptionsKey == item.OptionsKey);
            if (existing == null)
            {
                if (item.Quantity > 0)
                {
                    cart.Items.Add(new CartItemDocument
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        OptionsKey = item.OptionsKey
                    });
                }
            }
            else
            {
                existing.Quantity += item.Quantity;
                if (existing.Quantity <= 0)
                {
                    cart.Items.Remove(existing);
                }
            }

            // Enforce max lines (keep earliest items, remove overflow at tail)
            if (cart.Items.Count > _options.MaxLines)
            {
                cart.Items = cart.Items
                    .OrderByDescending(i => i.Quantity) 
                    .Take(_options.MaxLines)
                    .ToList();
            }

            cart.UpdatedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var newEtag = ComputeEtag(cart);

            if (!string.IsNullOrEmpty(ifMatchEtag) && ifMatchEtag != newEtag)
            {
                _logger.LogWarning("ETag mismatch on cart merge for subject {subjectId}", subjectId);
            }

            await _cache.SetAsync(key, cart, TimeSpan.FromSeconds(_options.TtlSeconds));
            return (cart, newEtag);
        }

        public async Task RemoveAsync(string subjectId, CancellationToken cancellationToken)
        {
            var key = BuildKey(subjectId);
            await _cache.ClearAsync(key);
        }

        private string BuildKey(string subjectId)
        {
            return string.Concat(_options.Prefix, subjectId);
        }

        private static string ComputeEtag(CartDocument cart)
        {
            var sb = new StringBuilder();
            foreach (var i in cart.Items.OrderBy(x => x.ProductId).ThenBy(x => x.OptionsKey))
            {
                sb.Append('|').Append(i.ProductId).Append(':').Append(i.OptionsKey).Append(':').Append(i.Quantity);
            }
            sb.Append("|u:").Append(cart.UpdatedAtUnix);

            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            return Convert.ToHexString(hash);
        }
    }
}


