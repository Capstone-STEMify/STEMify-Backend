using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Common.Interfaces.Event
{
    public interface IDomainEvent : IEvent
    {
        /// <summary>
        ///     Gets the identifier of the aggregate which has generated the event.
        /// </summary>
        dynamic AggregateId { get; }

        long AggregateSequenceNumber { get; }

        public IDomainEvent WithAggregate(dynamic aggregateId, long version);
    }
}
