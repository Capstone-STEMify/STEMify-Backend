using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Common.Domain
{
    public interface IBusinessRule
    {
        string Message { get; }
        int Status { get; }
        bool IsBroken();
    }
}
