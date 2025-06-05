using Contracts.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
    public class TeacherProfile : EntityBase<Guid>
    {
        

        //[ForeignKey(nameof(UserId))]
        //public ApplicationUser User { get; set; } 

        public string FullName { get; set; }
        public string? Bio { get; set; }
        public string? Specialization { get; set; }
    }
}
