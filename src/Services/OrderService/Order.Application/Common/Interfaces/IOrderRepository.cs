using Contracts.Abstractions.Persistence;

namespace Order.Application.Common.Interfaces
{
    public interface IOrderRepository : IRepositoryBaseAsync<Domain.Entities.Order, int>
    {
    }
}
