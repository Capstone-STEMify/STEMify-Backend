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
        public OrderRepository(
            OrderDbContext context,
            ISieveProcessor sieveProcessor)
            : base(context, sieveProcessor)
        {
        }
    }
}
