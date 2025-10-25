using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Abstractions.Persistence.Mongo
{
    public interface IMongoUnitOfWork<out TContext> : IUnitOfWork<TContext>
    where TContext : class, IMongoDbContext;
}
