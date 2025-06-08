using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classroom.Domain.Enums
{
    public enum ClassroomStatus
    {
        Active,
        Inactive,
        Archived,
        Deleted // soft delete
    }
}
