using System.Text;
using System.Text.Json;
using Shared.SeedWork;

namespace ApiGateway.Middleware
{
    public class ApiResultWrappingMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiResultWrappingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();
            if (
                path != null
                && (
                    path.StartsWith("/swagger")
                    || path.StartsWith("/swagger-ui")
                    || path.StartsWith("/favicon")
                    || path.EndsWith(".css")
                    || path.EndsWith(".js")
                    || path.EndsWith(".png")
                    || path.EndsWith(".html")
                )
            )
            {
                await _next(context);
                return;
            }
            var originalBodyStream = context.Response.Body;
            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);

                memoryStream.Seek(0, SeekOrigin.Begin);
                var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

                context.Response.Body = originalBodyStream;
                context.Response.ContentType = "application/json";

                if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
                {
                    object? result = null;
                    if (!string.IsNullOrWhiteSpace(responseBody))
                    {
                        try
                        {
                            result = JsonSerializer.Deserialize<object>(responseBody);
                        }
                        catch (JsonException)
                        {
                            // Not JSON, return as string
                            result = responseBody;
                        }
                    }

                    var wrapped = JsonSerializer.Serialize(
                        new ApiSuccessResult<object>(result, context.Response.StatusCode),
                        new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        }
                    );
                    await context.Response.WriteAsync(wrapped, Encoding.UTF8);
                }
                else
                {
                    // Error: wrap in ApiErrorResult
                    var errors = new List<string>();
                    if (!string.IsNullOrWhiteSpace(responseBody))
                    {
                        errors.Add(responseBody);
                    }

                    var wrapped = JsonSerializer.Serialize(
                        errors.Count > 1
                            ? new ApiErrorResult(errors, context.Response.StatusCode)
                            : new ApiErrorResult(
                                message: "An error occurred, Please try later",
                                statusCode: context.Response.StatusCode,
                                details: errors.FirstOrDefault()
                            ),
                        new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        }
                    );
                    await context.Response.WriteAsync(wrapped, Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                context.Response.Body = originalBodyStream;
                context.Response.StatusCode = 500;
                var error = JsonSerializer.Serialize(
                    new ApiErrorResult(
                        message: "An error occurred, Please try later",
                        statusCode: 500,
                        details: ex.Message
                    ),
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
                );
                await context.Response.WriteAsync(error, Encoding.UTF8);
            }
        }
    }
}
