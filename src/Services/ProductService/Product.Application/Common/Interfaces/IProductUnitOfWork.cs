using Contracts.Abstractions.Persistence.EfCore;
using Product.Application.Common.Interfaces.Repositories;

namespace Product.Application.Common.Interfaces
{
    public interface IProductUnitOfWork : IEfUnitOfWork
    {
        IPlanProductRepository PlanProducts { get; }
        IKitProductRepository KitProducts { get; }
        IEducationalProductRepository EducationalProducts { get; }
        IKitImageRepository KitImages { get; }
        IComponentRepository Components { get; }
        IProductRepository Products { get; }
        IKitComponentRepository KitComponents { get; }
        IInventoryReservationRepository InventoryReservations { get; }
    }
}
