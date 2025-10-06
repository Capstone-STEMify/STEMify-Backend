using Cart.Application.Common.Models;

namespace Cart.Application.Common.Interfaces.Cart
{
    public interface ICartStore
    {
        Task<CartDocument?> GetAsync(string subjectId, CancellationToken cancellationToken);

        Task<(CartDocument Cart, string Etag)> PutAsync(
            string subjectId,
            CartDocument cart,
            TimeSpan? ttl,
            CancellationToken cancellationToken);

        Task<(CartDocument Cart, string Etag)> MergeItemAsync(
            string subjectId,
            CartItemDocument item,
            string? ifMatchEtag,
            CancellationToken cancellationToken);

        Task RemoveAsync(string subjectId, CancellationToken cancellationToken);
    }
}


