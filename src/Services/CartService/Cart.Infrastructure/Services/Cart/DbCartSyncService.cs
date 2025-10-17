using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Common.Models;
using Cart.Application.Specifications;
using Cart.Infrastructure.Configurations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CartDomain = Cart.Domain.Entities;

namespace Cart.Infrastructure.Services.Cart
{
    public class DbCartSyncService : ICartSyncService
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly ILogger<DbCartSyncService> _logger;
        private readonly CartSyncOptions _options;

        public DbCartSyncService(
            ICartUnitOfWork unitOfWork,
            IOptions<CartSyncOptions> options,
            ILogger<DbCartSyncService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _options = options.Value;
        }

        public async Task SyncAsync(string userId, CartDocument cart, CancellationToken cancellationToken)
        {
            if (!_options.PersistLoggedInToDb)
            {
                return;
            }

            try
            {
                var spec = new CartByUserIdSpecification(userId);
                var dbCart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (dbCart == null)
                {
                    if (cart.Items.Any())
                    {
                        dbCart = new CartDomain.Cart
                        {
                            UserId = userId,
                            CartItems = new List<CartDomain.CartItem>()
                        };
                        await _unitOfWork.Carts.AddAsync(dbCart, cancellationToken);
                    }
                    else
                    {
                        return;
                    }
                }

                // Replace items with current cart snapshot
                dbCart.CartItems.Clear();

                foreach (var item in cart.Items)
                {
                    dbCart.CartItems.Add(new CartDomain.CartItem
                    {
                        CartId = dbCart.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    });
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogDebug("Successfully synced cart to database for user {UserId} with {ItemCount} items",
                    userId, cart.Items.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing cart to DB for user {UserId}", userId);
            }
        }

        public async Task ClearCartAsync(string userId, CancellationToken cancellationToken)
        {
            if (!_options.PersistLoggedInToDb)
            {
                return;
            }

            try
            {
                var spec = new CartByUserIdSpecification(userId);
                var dbCart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (dbCart == null)
                {
                    return;
                }

                dbCart.Status = Shared.Enums.CartStatus.Abandoned;

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clear cart to DB for user {UserId}", userId);
            }
        }

        public async Task MarkCheckedOutCartAsync(string userId, CancellationToken cancellationToken)
        {
            if (!_options.PersistLoggedInToDb)
            {
                return;
            }

            try
            {
                var spec = new CartByUserIdSpecification(userId);
                var dbCart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (dbCart == null)
                {
                    return;
                }

                dbCart.Status = Shared.Enums.CartStatus.CheckedOut;

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clear cart to DB for user {UserId}", userId);
            }
        }
    }
}