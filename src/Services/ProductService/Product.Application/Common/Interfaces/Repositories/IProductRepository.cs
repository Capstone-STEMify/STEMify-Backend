using Contracts.Abstractions.Persistence;

namespace Product.Application.Common.Interfaces.Repositories
{
    public interface IProductRepository : IRepositoryBaseAsync<Domain.Entities.Product, int> { }
}
