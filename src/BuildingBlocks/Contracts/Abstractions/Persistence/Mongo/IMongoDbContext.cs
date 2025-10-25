using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Contracts.Abstractions.Persistence.Mongo
{
    public interface IMongoDbContext : IDisposable
    {
        IMongoCollection<T> GetCollection<T>(string? name = null);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransaction(CancellationToken cancellationToken = default);
        void AddCommand(Func<Task> func);
    }

}
