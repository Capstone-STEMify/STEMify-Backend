using Infrastructure.Abstractions.Persistence.EfCore;
using Product.Application.Common.Interfaces.Repositories;
using Sieve.Services;

namespace Product.Infrastructure.Persistence.Repositories
{
    public class InventoryReservationRepository
        : EfRepositoryBase<ProductDbContext, Domain.Entities.InventoryReservation, int>,
        IInventoryReservationRepository
    {
        public InventoryReservationRepository(ProductDbContext context, ISieveProcessor sieveProcessor)
        : base(context, sieveProcessor) { }
    }
}
