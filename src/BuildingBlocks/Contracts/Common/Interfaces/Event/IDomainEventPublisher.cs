using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Common.Interfaces.Event
{
    public interface IDomainEventPublisher
    {
        Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default)
            where T : class, IDomainEvent;
        Task PublishAsync<T>(IEnumerable<T> domainEvents, CancellationToken cancellationToken = default)
            where T : class, IDomainEvent;
    }
}
