using System.Security.Cryptography;
using System.Text;

namespace ApiGateway.Middleware
{
    public class GuestSessionMiddleware
    {
        private readonly RequestDelegate _next;
        private const string CookieName = "guest_sid";
        private readonly TimeSpan _maxAge = TimeSpan.FromDays(7);

        public GuestSessionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sid = context.Request.Cookies[CookieName];
            if (string.IsNullOrEmpty(sid))
            {
                sid = GenerateOpaqueId();
                context.Response.Cookies.Append(
                    CookieName,
                    sid,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = context.Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        MaxAge = _maxAge,
                        Path = "/"
                    }
                );
            }

            // Expose to downstream as header for services
            context.Request.Headers["X-Session-Id"] = sid;

            await _next(context);
        }

        private static string GenerateOpaqueId()
        {
            var bytes = RandomNumberGenerator.GetBytes(16);
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}


