namespace Cart.API.Middleware
{
    public class GuestSessionAccessorMiddleware
    {
        private readonly RequestDelegate _next;
        public const string GuestSidItemKey = "GuestSid";
        private const string CookieName = "guest_sid";

        public GuestSessionAccessorMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sid = context.Request.Cookies[CookieName];
            if (string.IsNullOrEmpty(sid))
            {
                // Fallback to header
                sid = context.Request.Headers["X-Session-Id"].ToString();
            }

            if (!string.IsNullOrEmpty(sid))
            {
                context.Items[GuestSidItemKey] = sid;
            }

            await _next(context);
        }
    }
}


