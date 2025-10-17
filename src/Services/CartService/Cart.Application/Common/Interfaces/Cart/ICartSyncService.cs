using Cart.Application.Common.Models;

namespace Cart.Application.Common.Interfaces.Cart
{
    public interface ICartSyncService
    {
        Task SyncAsync(string userId, CartDocument cart, CancellationToken cancellationToken);
        Task ClearCartAsync(string userId, CancellationToken cancellationToken);
        Task MarkCheckedOutCartAsync(string userId, CancellationToken cancellationToken);
    }
}


