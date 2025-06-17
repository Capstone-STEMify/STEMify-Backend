using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Shared.Exceptions
{
    public class IdentityException(
        string message,
        int statusCode = StatusCodes.Status400BadRequest,
        System.Exception? innerException = null,
        params string[] errors
    ) : CustomException(message, statusCode, innerException, errors);
}
