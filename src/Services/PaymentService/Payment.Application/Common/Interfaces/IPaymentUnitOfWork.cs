using Contracts.Abstractions.Persistence.EfCore;

namespace Payment.Application.Common.Interfaces
{
    public interface IPaymentUnitOfWork : IEfUnitOfWork
    {
        IPaymentRepository Payments { get; }
    }
}
