using Contracts.Abstractions.Persistence.EfCore;

namespace Order.Application.Common.Interfaces
{
    public interface IOrderUnitOfWork : IEfUnitOfWork
    {
        IOrderRepository Orders { get; }
    }
}
