using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Domain.Enums;
using Shared.Exceptions;

namespace Identity.Domain.Exceptions
{
    public class InvalidUserRoleException : DomainException
    {
        public InvalidUserRoleException(UserRole currentRole, string action)
            : base(
                $"User with role {currentRole} cannot perform action: {action}",
                "INVALID_USER_ROLE"
            ) { }
    }
}
