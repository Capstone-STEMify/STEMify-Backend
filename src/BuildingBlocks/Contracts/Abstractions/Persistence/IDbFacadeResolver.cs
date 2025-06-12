using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Abstractions.Persistence
{
    public interface IDbFacadeResolver
    {
        DatabaseFacade Database { get; }
    }
}
