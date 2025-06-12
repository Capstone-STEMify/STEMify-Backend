using Infrastructure.Abstractions.Persistence.EfCore;
using Resource.Application.Common.Interfaces.Repositories;
using Resource.Domain.Entities;
using Resource.Infrastructure.Persistence;
using Sieve.Services;

namespace Resource.Infrastructure.Repositories;

public class CategoryRepository : EfRepositoryBase<ResourceDbContext, Category, int>, ICategoryRepository
{
    public CategoryRepository(ResourceDbContext context, ISieveProcessor sieveProcessor) : base(context, sieveProcessor)
    {
    }
}