using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Common.Interfaces.Persistence
{
    public interface ITxDbContextExecution
    {
        public Task ExecuteTransactionalAsync(Func<Task> action, CancellationToken cancellationToken = default);
        public Task<T> ExecuteTransactionalAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken = default);
    }
}
