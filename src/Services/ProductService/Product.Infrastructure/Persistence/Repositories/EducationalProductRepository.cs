using Infrastructure.Abstractions.Persistence.EfCore;
using Product.Application.Common.Interfaces.Repositories;
using Product.Domain.Entities;
using Sieve.Services;

namespace Product.Infrastructure.Persistence.Repositories
{
    public class EducationalProductRepository
        : EfRepositoryBase<ProductDbContext, EducationalProduct, int>,
        IEducationalProductRepository
    {
        public EducationalProductRepository(ProductDbContext context, ISieveProcessor sieveProcessor)
        : base(context, sieveProcessor) { }
    }
}
