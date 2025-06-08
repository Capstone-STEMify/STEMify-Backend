using Contracts.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classroom.Domain.Entities
{
    public class ClassroomResource : EntityBase<int>
    {
        public int ClassroomId { get; set; }
        public int ResourceId { get; set; }

        // Navigation properties
        public virtual Classroom Classroom { get; set; } = null!;
    }
}
