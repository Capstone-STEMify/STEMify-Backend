using Contracts.Common.Interfaces;
using Contracts.Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common
{
    /// <summary>
    /// Improved Repository Base Implementation
    /// - Removed transaction management (belongs to Unit of Work)
    /// - Enhanced Specification pattern integration with SpecificationEvaluator
    /// - Follows Single Responsibility Principle
    /// </summary>
    public class RepositoryBaseAsync<T, K, TContext> : RepositoryQueryBase<T, K, TContext>, IRepositoryBaseAsync<T, K, TContext>
        where T : EntityBase<K>
        where TContext : DbContext
    {
        protected readonly TContext _dbcontext;

        public RepositoryBaseAsync(TContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext ?? throw new ArgumentNullException(nameof(dbcontext));
        }

        #region ✅ Specification Pattern Methods - Complete Implementation

        /// <summary>
        /// Gets a single entity using specification with full feature support
        /// </summary>
        public async Task<T?> GetEntityWithSpecAsync(ISpecification<T> spec)
        {
            var query = _dbcontext.Set<T>().AsQueryable();
            var specQuery = SpecificationEvaluator<T>.GetQuery(query, spec);
            return await specQuery.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets multiple entities using specification with full feature support
        /// </summary>
        public async Task<IEnumerable<T>> GetEntitiesWithSpecAsync(ISpecification<T> spec)
        {
            var query = _dbcontext.Set<T>().AsQueryable();
            var specQuery = SpecificationEvaluator<T>.GetQuery(query, spec);
            return await specQuery.ToListAsync();
        }

        /// <summary>
        /// Counts entities using specification (optimized for counting)
        /// </summary>
        public async Task<int> CountAsync(ISpecification<T> spec)
        {
            var query = _dbcontext.Set<T>().AsQueryable();
            var specQuery = SpecificationEvaluator<T>.GetQueryForCount(query, spec);
            return await specQuery.CountAsync();
        }

        /// <summary>
        /// Counts all entities
        /// </summary>
        public async Task<int> CountAsync()
        {
            return await _dbcontext.Set<T>().CountAsync();
        }

        #endregion

        #region ✅ Basic CRUD Operations - No SaveChanges (Unit of Work responsibility)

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

        public Task UpdateAsync(T entity)
        {
            if (_dbcontext.Entry(entity).State == EntityState.Unchanged)
                return Task.CompletedTask;

            T? exist = _dbcontext.Set<T>().Find(entity.Id);
            if (exist != null)
            {
                _dbcontext.Entry(exist).CurrentValues.SetValues(entity);
            }
            return Task.CompletedTask;
        }

        public Task UpdateListAsync(IEnumerable<T> entities)
        {
            _dbcontext.Set<T>().UpdateRange(entities);
            return Task.CompletedTask;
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

        #endregion

        // ❌ REMOVED: Transaction methods - these are Unit of Work responsibility
        // public Task<IDbContextTransaction> BeginTransactionAsync() => _dbcontext.Database.BeginTransactionAsync();
        // public async Task EndTransactionAsync() { await _dbcontext.SaveChangesAsync(); await _dbcontext.Database.CommitTransactionAsync(); }
        // public Task RollBackTransactionAsync() => _dbcontext.Database.RollbackTransactionAsync();
    }
}
