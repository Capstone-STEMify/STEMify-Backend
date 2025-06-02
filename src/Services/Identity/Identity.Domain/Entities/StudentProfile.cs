using Contracts.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
    public class StudentProfile : EntityBase<Guid>
    {
       
        //public ApplicationUser User { get; set; } 
        public string FullName { get; set; }
        public string? Bio { get; set; }
        public string? Major { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
    
}
