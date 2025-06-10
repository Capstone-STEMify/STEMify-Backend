using Contracts.Common.Interfaces;
using Contracts.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common
{
    public class RepositoryBaseAsync<T, K, TContext> : RepositoryQueryBase<T, K, TContext>, IRepositoryBaseAsync<T, K, TContext> where T : EntityBase<K> where TContext : DbContext
    {
        protected readonly TContext _dbcontext;

        public RepositoryBaseAsync(TContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext ?? throw new ArgumentNullException(nameof(dbcontext));
        }
        public Task<IDbContextTransaction> BeginTransactionAsync() => _dbcontext.Database.BeginTransactionAsync();

        public async Task<K> CreateAsync(T entity)
        {
            await _dbcontext.Set<T>().AddAsync(entity);
            return entity.Id;
        }

        public async Task<IList<K>> CreateListAsync(IEnumerable<T> entities)
        {
            await _dbcontext.Set<T>().AddRangeAsync(entities);
            return entities.Select(x => x.Id).ToList();
        }

        public Task DeleteAsync(T entity)
        {
            _dbcontext.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }

        public Task DeleteListAsync(IEnumerable<T> entities)
        {
            _dbcontext.Set<T>().RemoveRange(entities);
            return Task.CompletedTask;
        }

        // ✅ NEW: Specification Pattern Methods
        public async Task<T?> GetEntityWithSpecAsync(ISpecification<T> spec)
        {
            var query = _dbcontext.Set<T>().AsQueryable();
            return await spec.ApplyCriteria(query).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetEntitiesWithSpecAsync(ISpecification<T> spec)
        {
            var query = _dbcontext.Set<T>().AsQueryable();
            return await spec.ApplyCriteria(query).ToListAsync();
        }

        public async Task<int> CountAsync(ISpecification<T> spec)
        {
            var query = _dbcontext.Set<T>().AsQueryable();
            if (spec.Criteria != null)
                query = query.Where(spec.Criteria);
            return await query.CountAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _dbcontext.Set<T>().CountAsync();
        }

        public async Task EndTransactionAsync()
        {
            await _dbcontext.SaveChangesAsync();
            await _dbcontext.Database.CommitTransactionAsync();
        }

        public Task RollBackTransactionAsync() => _dbcontext.Database.RollbackTransactionAsync();


        public Task UpdateAsync(T entity)
        {
            if (_dbcontext.Entry(entity).State == EntityState.Unchanged) return Task.CompletedTask;
            T? exist = _dbcontext.Set<T>().Find(entity.Id);
            if (exist != null)
            {
                _dbcontext.Entry(exist).CurrentValues.SetValues(entity);
            }
            return Task.CompletedTask;
        }

        public Task UpdateListAsync(IEnumerable<T> entities) => _dbcontext.Set<T>().AddRangeAsync(entities);
    }
}
