using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Abstractions.Caching
{
    public enum CacheSerializationType
    {
        Json = 0,
        MessagePack = 1,
    }
}
