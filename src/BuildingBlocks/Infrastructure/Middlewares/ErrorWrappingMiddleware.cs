using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Exceptions;
using Shared.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Middlewares
{
    public class ErrorWrappingMiddleware
    {
        private readonly IHostEnvironment _env;
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorWrappingMiddleware> _logger;

        public ErrorWrappingMiddleware(IHostEnvironment env,
            RequestDelegate next, ILogger<ErrorWrappingMiddleware> logger)
        {
            _env = env;
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Pass the request to the next middleware in the pipeline
                await _next(context);
            }
            catch (NotFoundException ex)
            {
                _logger.LogError(ex, ex.Message);
                await WriteToResponse(context, StatusCodes.Status404NotFound, ex);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, ex.Message);
                await WriteToResponse(context, StatusCodes.Status400BadRequest, ex);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, ex.Message);
                await WriteToResponse(context, StatusCodes.Status400BadRequest, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await WriteToResponse(context, StatusCodes.Status500InternalServerError, ex);
            }
        }


        // Format the error response
        private async Task WriteToResponse(HttpContext context, int statusCode, Exception ex)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            // Show stack trace in development mode for debugging purposes
            var response = _env.IsDevelopment()
                ? new ApiErrorResult(ex.Message, statusCode, ex.StackTrace)
                : new ApiErrorResult(ex.Message, statusCode, "An unexpected error occurred.");

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
