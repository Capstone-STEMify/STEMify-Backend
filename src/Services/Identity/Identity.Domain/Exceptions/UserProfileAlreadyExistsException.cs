using Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Exceptions
{
    public class UserProfileAlreadyExistsException : DomainException
    {
        public UserProfileAlreadyExistsException(string profileType)
            : base($"{profileType} profile already exists", "PROFILE_ALREADY_EXISTS")
        {
        }
    }
}
