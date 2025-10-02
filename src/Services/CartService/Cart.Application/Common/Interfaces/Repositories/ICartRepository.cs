using Contracts.Abstractions.Persistence;

namespace Cart.Application.Common.Interfaces.Repositories
{
    public interface ICartRepository : IRepositoryBaseAsync<Domain.Entities.Cart, int> { }
}
