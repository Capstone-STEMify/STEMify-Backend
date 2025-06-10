using Contracts.Common.Interfaces;
using Contracts.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common
{
    /// <summary>
    /// Improved Unit of Work Implementation
    /// - Focused on transaction management and coordination
    /// - Simplified repository access
    /// - Better separation of concerns
    /// </summary>
    public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
    {
        private readonly TContext _context;
        private readonly ConcurrentDictionary<string, object> _repositories = new();
        private IDbContextTransaction? _currentTransaction;

        public UnitOfWork(TContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region Transaction Management (Core UoW Responsibility)

        /// <summary>
        /// Commits all changes to the database
        /// </summary>
        public Task<int> CommitAsync()
        {
            return _context.SaveChangesAsync();
        }

        /// <summary>
        /// Begins a database transaction
        /// </summary>
        public Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return _context.Database.BeginTransactionAsync();
        }

        /// <summary>
        /// Commits the current transaction
        /// </summary>
        public Task CommitTransactionAsync()
        {
            return _context.Database.CommitTransactionAsync();
        }

        /// <summary>
        /// Rolls back the current transaction
        /// </summary>
        public Task RollbackTransactionAsync()
        {
            return _context.Database.RollbackTransactionAsync();
        }

        #endregion

        #region Repository Factory (Simplified - but still uses reflection for generic scenarios)

        /// <summary>
        /// Gets or creates a repository for the specified entity type
        /// Note: In production, prefer dependency injection of specific repositories
        /// This generic method is useful for dynamic scenarios but harder to test
        /// </summary>
        public IRepositoryBaseAsync<T, K, TContext> Repository<T, K>() where T : EntityBase<K>
        {
            var type = typeof(T).Name;

            return (IRepositoryBaseAsync<T, K, TContext>)_repositories.GetOrAdd(type, t =>
            {
                var repoType = typeof(RepositoryBaseAsync<,,>).MakeGenericType(typeof(T), typeof(K), typeof(TContext));
                return Activator.CreateInstance(repoType, _context)
                    ?? throw new InvalidOperationException($"Could not create repository instance for {t}");
            });
        }

        #endregion

        #region Resource Management

        /// <summary>
        /// Disposes the unit of work and its context
        /// </summary>
        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
        }

        #endregion
    }
}
