using Contracts.Abstractions.Persistence;

namespace Product.Application.Common.Interfaces.Repositories
{
    public interface IInventoryReservationRepository : IRepositoryBaseAsync<Domain.Entities.InventoryReservation, int> { }
}
