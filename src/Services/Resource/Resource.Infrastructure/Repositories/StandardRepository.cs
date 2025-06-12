using Infrastructure.Abstractions.Persistence.EfCore;
using Resource.Application.Common.Interfaces.Repositories;
using Resource.Domain.Entities;
using Resource.Infrastructure.Persistence;
using Sieve.Services;

namespace Resource.Infrastructure.Repositories;

public class StandardRepository : EfRepositoryBase<ResourceDbContext, Standard, int>, IStandardRepository
{
    public StandardRepository(ResourceDbContext context, ISieveProcessor sieveProcessor) : base(context, sieveProcessor)
    {
    }
}