using ApiGateway.Extensions;
using ApiGateway.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System.Threading.RateLimiting;
using Yarp.ReverseProxy.Transforms;

namespace ApiGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Observability - logging + metrics
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Services.AddLogging();
            builder.Services.AddHttpLogging(o => { }); // Request/response logging
            builder.Services.AddOpenTelemetry()
                .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddRuntimeInstrumentation())
                .WithTracing(t => t.AddAspNetCoreInstrumentation());

            // Memory caching
            builder.Services.AddMemoryCache();

            // YARP with caching, retries, failover
            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
                .AddTransforms(builderContext =>
                {
                    // Optional: add custom headers for observability
                    builderContext.AddRequestTransform(async transformContext =>
                    {
                        transformContext.ProxyRequest.Headers.Add("X-Gateway", "YARP");
                        await Task.CompletedTask;
                    });
                });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddApiServices(builder.Configuration);

            // Rate limiting
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("fixed", opt =>
                {
                    opt.PermitLimit = 100;
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.QueueLimit = 0;
                });
            });

            // Health checks
            builder.Services.AddHealthChecks();

            var app = builder.Build();

            app.UseCors("customPolicy");

            // Observability
            app.UseHttpLogging();

            app.UseMiddleware<ErrorWrappingApiMiddleware>();
            app.UseMiddleware<ApiResultWrappingMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRateLimiter(new RateLimiterOptions
            {
                GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: "global",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 100,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        })),
                RejectionStatusCode = 429
            });

            // API Gateway
            app.MapReverseProxy();

            app.MapHealthChecks("/health");

            app.MapGet("/", () => "API Gateway is running");

            app.Run();
        }
    }
}
