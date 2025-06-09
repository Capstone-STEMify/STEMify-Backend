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
    public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
    {
        private readonly TContext _context;
        public UnitOfWork(TContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public Task<int> CommitAsync()
        {
            return _context.SaveChangesAsync();
        }

        public Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return _context.Database.BeginTransactionAsync();
        }

        public Task CommitTransactionAsync()
        {
            return _context.Database.CommitTransactionAsync();
        }

        public Task RollbackTransactionAsync()
        {
            return _context.Database.RollbackTransactionAsync();
        }
    }

    // ✅ NEW: Generic UnitOfWork Implementation
    public class GenericUnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
    {
        private readonly TContext _context;
        private readonly ConcurrentDictionary<string, object> _repositories = new();

        public GenericUnitOfWork(TContext context)
        {
            _context = context;
        }

        public IRepositoryBaseAsync<T, K, DbContext> Repository<T, K>() where T : EntityBase<K>
        {
            var type = typeof(T).Name;

            return (IRepositoryBaseAsync<T, K, DbContext>)_repositories.GetOrAdd(type, t =>
            {
                var repoType = typeof(RepositoryBaseAsync<,,>).MakeGenericType(typeof(T), typeof(K), typeof(TContext));
                return Activator.CreateInstance(repoType, _context)
                    ?? throw new InvalidOperationException($"Could not create repository instance for {t}");
            });
        }

        public async Task<bool> CompleteAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return _context.Database.BeginTransactionAsync();
        }

        public Task CommitTransactionAsync()
        {
            return _context.Database.CommitTransactionAsync();
        }

        public Task RollbackTransactionAsync()
        {
            return _context.Database.RollbackTransactionAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
