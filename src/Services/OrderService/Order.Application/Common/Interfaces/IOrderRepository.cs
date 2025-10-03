using Order.Domain.Entities;

namespace Order.Application.Common.Interfaces
{
    public interface IOrderRepository
    {
        Task<Domain.Entities.Order?> GetByIdAsync(int id);
        Task<Domain.Entities.Order?> GetByOrderNumberAsync(string orderNumber);
        Task<IEnumerable<Domain.Entities.Order>> GetByBuyerIdAsync(Guid buyerId);
        Task<Domain.Entities.Order> CreateAsync(Domain.Entities.Order order);
        Task<Domain.Entities.Order> UpdateAsync(Domain.Entities.Order order);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Domain.Entities.Order>> GetAllAsync();
        Task<bool> ExistsAsync(int id);
    }
}
