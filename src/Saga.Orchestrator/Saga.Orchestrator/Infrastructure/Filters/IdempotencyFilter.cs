using Infrastructure.Idempotency;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace Saga.Orchestrator.Infrastructure.Filters;

public class IdempotencyFilter : IAsyncActionFilter
{
    private readonly IIdempotencyService _idempotencyService;

    public IdempotencyFilter(IIdempotencyService idempotencyService)
    {
        _idempotencyService = idempotencyService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (!request.Headers.TryGetValue("Idempotency-Key", out var keyValues))
        {
            context.Result = new BadRequestObjectResult(new { message = "Missing Idempotency-Key header" });
            return;
        }
        var key = keyValues.ToString();
        var scopeKey = $"{request.Method}:{request.Path}:{key}";

        // If there is a cached response, return it
        if (await _idempotencyService.ExistsAsync(scopeKey, context.HttpContext.RequestAborted))
        {
            var cached = await _idempotencyService.GetResultAsync<StoredResponse>(scopeKey, context.HttpContext.RequestAborted);
            if (cached is not null)
            {
                context.Result = ToActionResult(cached);
                return;
            }
        }

        // Execute and store
        var stored = await _idempotencyService.ExecuteAsync(
            scopeKey,
            async ct =>
            {
                var executed = await next();
                var stored = FromActionResult(executed.Result);
                return stored;
            },
            TimeSpan.FromMinutes(30),
            context.HttpContext.RequestAborted
        );

        context.Result = ToActionResult(stored);
    }

    private static StoredResponse FromActionResult(IActionResult? result)
    {
        switch (result)
        {
            case ObjectResult obj:
                return new StoredResponse
                {
                    StatusCode = obj.StatusCode ?? 200,
                    ContentType = "application/json",
                    Body = obj.Value is null ? null : JsonSerializer.Serialize(obj.Value)
                };
            case ContentResult content:
                return new StoredResponse
                {
                    StatusCode = content.StatusCode ?? 200,
                    ContentType = string.IsNullOrEmpty(content.ContentType) ? "text/plain" : content.ContentType!,
                    Body = content.Content
                };
            case StatusCodeResult status:
                return new StoredResponse
                {
                    StatusCode = status.StatusCode,
                    ContentType = null,
                    Body = null
                };
            default:
                return new StoredResponse
                {
                    StatusCode = 200,
                    ContentType = null,
                    Body = null
                };
        }
    }

    private static IActionResult ToActionResult(StoredResponse stored)
    {
        if (!string.IsNullOrEmpty(stored.ContentType))
        {
            return new ContentResult
            {
                StatusCode = stored.StatusCode,
                ContentType = stored.ContentType,
                Content = stored.Body
            };
        }
        return new StatusCodeResult(stored.StatusCode);
    }
}

public class StoredResponse
{
    public int StatusCode { get; set; }
    public string? ContentType { get; set; }
    public string? Body { get; set; }
}


