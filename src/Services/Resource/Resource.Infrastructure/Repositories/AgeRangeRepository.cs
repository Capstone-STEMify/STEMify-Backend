using Infrastructure.Abstractions.Persistence.EfCore;
using Resource.Application.Common.Interfaces.Repositories;
using Resource.Domain.Entities;
using Resource.Infrastructure.Persistence;
using Sieve.Services;

namespace Resource.Infrastructure.Repositories;

public class AgeRangeRepository : EfRepositoryBase<ResourceDbContext, AgeRange, int>, IAgeRangeRepository
{
    public AgeRangeRepository(ResourceDbContext context, ISieveProcessor sieveProcessor) : base(context, sieveProcessor)
    {
    }
}