using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cart;
using Cart.Application.Common.Models;
using Cart.Infrastructure.Configurations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Cart.Application.Specifications;
using System.Collections.Generic;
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
                    dbCart = new CartDomain.Cart
                    {
                        UserId = userId,
                        CartItems = new List<CartDomain.CartItem>()
                    };
                    await _unitOfWork.Carts.AddAsync(dbCart, cancellationToken);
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing cart to DB for user {userId}", userId);
            }
        }
    }
}


