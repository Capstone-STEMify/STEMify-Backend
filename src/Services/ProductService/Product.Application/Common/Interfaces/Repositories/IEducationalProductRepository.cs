using Contracts.Abstractions.Persistence;
using Product.Domain.Entities;

namespace Product.Application.Common.Interfaces.Repositories
{
    public interface IEducationalProductRepository : IRepositoryBaseAsync<EducationalProduct, int> { }
}
