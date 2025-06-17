using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Domain.Enums;
using Shared.Exceptions;

namespace Identity.Domain.Exceptions
{
    public class UserCannotLoginException : DomainException
    {
        public UserCannotLoginException(UserStatus status, bool emailConfirmed)
            : base(
                $"User cannot login. Status: {status}, Email confirmed: {emailConfirmed}",
                "USER_CANNOT_LOGIN"
            ) { }
    }
}
