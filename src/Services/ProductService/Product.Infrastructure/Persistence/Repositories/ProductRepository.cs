using Infrastructure.Abstractions.Persistence.EfCore;
using Product.Application.Common.Interfaces.Repositories;
using Sieve.Services;

namespace Product.Infrastructure.Persistence.Repositories
{
    public class ProductRepository
        : EfRepositoryBase<ProductDbContext, Domain.Entities.Product, int>,
        IProductRepository
    {
        public ProductRepository(ProductDbContext context, ISieveProcessor sieveProcessor)
        : base(context, sieveProcessor) { }
    }
}
