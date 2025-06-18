using System.Text.Json;
using Grpc.Core;
using ServiceStack.Messaging;
using Shared.SeedWork;

namespace ApiGateway.Middleware
{
    public class ErrorWrappingApiMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorWrappingApiMiddleware> _logger;
        private readonly JsonSerializerOptions _jsonSerializerOptions;
        private readonly IHostEnvironment _env;

        public ErrorWrappingApiMiddleware(
            RequestDelegate next,
            ILogger<ErrorWrappingApiMiddleware> logger,
            IHostEnvironment env
        )
        {
            _next = next;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
            _env = env;
        }

        public async Task Invoke(HttpContext context, IWebHostEnvironment env)
        {
            //var message = string.Empty;
            //var messageDetail = string.Empty;
            //object response;
            try
            {
                await _next.Invoke(context);
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(
                    "ErrorWrappingMiddleware OperationCanceledException {0} {1}",
                    ex.Message,
                    ex
                );

                await HandleExceptionAsync(
                    context,
                    ex,
                    StatusCodes.Status504GatewayTimeout,
                    "Response timeout, please try again later."
                );
            }
            catch (RpcException ex)
            {
                _logger.LogWarning(
                    ex,
                    "gRPC error: {Status} - {Detail}",
                    ex.StatusCode,
                    ex.Status.Detail
                );
                var statusCode = ex.StatusCode switch
                {
                    StatusCode.InvalidArgument => StatusCodes.Status400BadRequest,
                    StatusCode.NotFound => StatusCodes.Status404NotFound,
                    StatusCode.AlreadyExists => StatusCodes.Status409Conflict,
                    StatusCode.Unauthenticated => StatusCodes.Status401Unauthorized,
                    StatusCode.PermissionDenied => StatusCodes.Status403Forbidden,
                    StatusCode.Unavailable => StatusCodes.Status503ServiceUnavailable,
                    _ => StatusCodes.Status500InternalServerError,
                };
                var errorResult = new ApiErrorResult(
                    ex.Status.Detail,
                    statusCode,
                    "gRPC service error"
                );
                await WriteToResponse(context, statusCode, errorResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex, StatusCodes.Status500InternalServerError);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception ex,
            int statusCode,
            string? customMessage = null
        )
        {
            if (context.Response.HasStarted)
                return;

            var message = customMessage ?? ex.Message;
            var detail = _env.IsDevelopment() ? ex.StackTrace : "An unexpected error occurred.";

            var errorResult = new ApiErrorResult(message, statusCode, detail);

            await WriteToResponse(context, statusCode, errorResult);
        }

        private async Task WriteToResponse(
            HttpContext context,
            int statusCode,
            ApiErrorResult errorResult
        )
        {
            if (context.Response.HasStarted)
                return;

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            context.Response.Headers.Remove("Content-Length");

            await context.Response.WriteAsJsonAsync(errorResult, _jsonSerializerOptions);
        }
    }
}
