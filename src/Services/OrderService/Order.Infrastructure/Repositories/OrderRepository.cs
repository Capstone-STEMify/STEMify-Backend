using Infrastructure.Abstractions.Persistence.EfCore;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Order.Application.Common.Interfaces;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using Sieve.Services;

namespace Order.Infrastructure.Repositories
{
    public class OrderRepository : EfRepositoryBase<OrderDbContext, Domain.Entities.Order, int>,
        IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(
            OrderDbContext context,
            ISieveProcessor sieveProcessor)
            : base(context, sieveProcessor)
        {
        }

        public async Task<Domain.Entities.Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.OrderHistories)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Domain.Entities.Order?> GetByOrderNumberAsync(string orderNumber)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.OrderHistories)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
        }

        public async Task<IEnumerable<Domain.Entities.Order>> GetByBuyerIdAsync(Guid buyerId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.OrderHistories)
                .Where(o => o.BuyerId == buyerId)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
        }

        public async Task<Domain.Entities.Order> CreateAsync(Domain.Entities.Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Domain.Entities.Order> UpdateAsync(Domain.Entities.Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Domain.Entities.Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.OrderHistories)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Orders.AnyAsync(o => o.Id == id);
        }
    }
}
