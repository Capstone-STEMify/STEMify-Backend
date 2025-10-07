using System.Security.Claims;
using System.Threading.RateLimiting;
using ApiGateway.Extensions;
using ApiGateway.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Yarp.ReverseProxy.Configuration;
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
            builder
                .Services.AddOpenTelemetry()
                .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddRuntimeInstrumentation())
                .WithTracing(t => t.AddAspNetCoreInstrumentation());

            // Memory caching
            builder.Services.AddMemoryCache();

            builder.Services.AddApiServices(builder.Configuration);

            builder.Services.AddAuthorization(options =>
            {
                // Single role policies
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

                options.AddPolicy("TeacherOnly", policy => policy.RequireRole("Teacher"));

                options.AddPolicy("StaffOnly", policy => policy.RequireRole("Staff"));

                options.AddPolicy("StudentOnly", policy => policy.RequireRole("Student"));

                // Multiple role policies
                options.AddPolicy(
                    "AdminOrTeacher",
                    policy => policy.RequireRole("Admin", "Teacher")
                );

                options.AddPolicy("AdminOrStaff", policy => policy.RequireRole("Admin", "Staff"));

                options.AddPolicy(
                    "TeacherOrStaff",
                    policy => policy.RequireRole("Teacher", "Staff")
                );

                options.AddPolicy(
                    "StaffOrStudent",
                    policy => policy.RequireRole("Staff", "Student")
                );

                options.AddPolicy(
                    "TeacherOrStudent",
                    policy => policy.RequireRole("Teacher", "Student")
                );

                // Hierarchical policies (Admin can access everything)
                options.AddPolicy(
                    "AdminOrTeacherOrStaff",
                    policy => policy.RequireRole("Admin", "Teacher", "Staff")
                );

                options.AddPolicy(
                    "AdminOrTeacherOrStudent",
                    policy => policy.RequireRole("Admin", "Teacher", "Student")
                );

                options.AddPolicy(
                    "AdminOrStaffOrStudent",
                    policy => policy.RequireRole("Admin", "Staff", "Student")
                );

                options.AddPolicy(
                    "TeacherOrStaffOrStudent",
                    policy => policy.RequireRole("Teacher", "Staff", "Student")
                );

                // All authenticated users
                options.AddPolicy(
                    "AllRoles",
                    policy => policy.RequireRole("Admin", "Teacher", "Staff", "Student")
                );

                // Educational staff (Admin, Teacher, Staff - excluding Students)
                options.AddPolicy(
                    "EducationalStaff",
                    policy => policy.RequireRole("Admin", "Teacher", "Staff")
                );

                // Management roles (Admin, Staff)
                options.AddPolicy("Management", policy => policy.RequireRole("Admin", "Staff"));

                // Academic roles (Admin, Teacher)
                options.AddPolicy("Academic", policy => policy.RequireRole("Admin", "Teacher"));
            });

            // YARP with caching, retries, failover
            builder
                .Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
                .AddTransforms(builderContext =>
                {
                    // Pass through authentication headers
                    builderContext.AddRequestTransform(async transformContext =>
                    {
                        transformContext.ProxyRequest.Headers.Add("X-Gateway", "YARP");

                        // Pass through the original Authorization header
                        //if (transformContext.HttpContext.Request.Headers.ContainsKey("Authorization"))
                        //{
                        //    var authHeader = transformContext.HttpContext.Request.Headers["Authorization"].ToString();
                        //    transformContext.ProxyRequest.Headers.Add("Authorization", authHeader);
                        //}

                        // Add user context headers
                        if (transformContext.HttpContext.User.Identity?.IsAuthenticated == true)
                        {
                            if (transformContext.ProxyRequest.Headers.Contains("Authorization"))
                            {
                                transformContext.ProxyRequest.Headers.Remove("Authorization");
                            }

                            var authHeader = transformContext
                                .HttpContext.Request.Headers["Authorization"]
                                .ToString();
                            transformContext.ProxyRequest.Headers.Add("Authorization", authHeader);

                            var userId =
                                transformContext.HttpContext.User.FindFirst("sub")?.Value
                                ?? transformContext
                                    .HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                                    ?.Value;
                            var userRole = transformContext
                                .HttpContext.User.FindFirst(ClaimTypes.Role)
                                ?.Value;
                            var userName = transformContext
                                .HttpContext.User.FindFirst(ClaimTypes.Name)
                                ?.Value;

                            if (!string.IsNullOrEmpty(userId))
                                transformContext.ProxyRequest.Headers.Add("X-User-Id", userId);

                            if (!string.IsNullOrEmpty(userRole))
                                transformContext.ProxyRequest.Headers.Add("X-User-Role", userRole);

                            if (!string.IsNullOrEmpty(userName))
                                transformContext.ProxyRequest.Headers.Add("X-User-Name", userName);
                        }

                        await Task.CompletedTask;
                    });
                })
                .AddConfigFilter<AuthorizationPolicyConfigFilter>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Rate limiting
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter(
                    "fixed",
                    opt =>
                    {
                        opt.PermitLimit = 100;
                        opt.Window = TimeSpan.FromMinutes(1);
                        opt.QueueLimit = 0;
                    }
                );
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

            // Guest session cookie issuance
            app.UseMiddleware<GuestSessionMiddleware>();

            app.UseRateLimiter(
                new RateLimiterOptions
                {
                    GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                        RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: "global",
                            factory: _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 100,
                                Window = TimeSpan.FromMinutes(1),
                                QueueLimit = 0,
                            }
                        )
                    ),
                    RejectionStatusCode = 429,
                }
            );

            // API Gateway
            app.MapReverseProxy(proxyPipeline =>
            {
                proxyPipeline.UseAuthentication();
                proxyPipeline.UseAuthorization();
            });

            app.MapHealthChecks("/health");

            app.MapGet("/", () => "API Gateway is running");

            app.Run();
        }
    }
}
