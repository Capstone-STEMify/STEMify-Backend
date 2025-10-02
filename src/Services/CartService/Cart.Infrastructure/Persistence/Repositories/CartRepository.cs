using Cart.Application.Common.Interfaces.Repositories;
using Infrastructure.Abstractions.Persistence.EfCore;
using Sieve.Services;

namespace Cart.Infrastructure.Persistence.Repositories
{
    public class CartRepository
        : EfRepositoryBase<CartDbContext, Domain.Entities.Cart, int>,
        ICartRepository
    {
        public CartRepository(CartDbContext context, ISieveProcessor sieveProcessor)
        : base(context, sieveProcessor) { }
    }
}
