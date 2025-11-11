using ApiGateway.Extensions;
using ApiGateway.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Yarp.ReverseProxy.Transforms;
using System.Text.Json;
using System.Text;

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

                options.AddPolicy("OrganizationAdminOnly", policy => policy.RequireRole("OrganizationAdmin"));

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

                options.AddPolicy("AdminOrOrganizationAdmin", policy => policy.RequireRole("Admin", "OrganizationAdmin"));
                options.AddPolicy("TeacherOrOrganizationAdmin", policy => policy.RequireRole("Teacher", "OrganizationAdmin"));
                options.AddPolicy("StaffOrOrganizationAdmin", policy => policy.RequireRole("Staff", "OrganizationAdmin"));
                options.AddPolicy("StudentOrOrganizationAdmin", policy => policy.RequireRole("Student", "OrganizationAdmin"));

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
                
                options.AddPolicy("AdminOrTeacherOrOrganizationAdmin", policy => policy.RequireRole("Admin", "Teacher", "OrganizationAdmin"));
                options.AddPolicy("AdminOrStaffOrOrganizationAdmin", policy => policy.RequireRole("Admin", "Staff", "OrganizationAdmin"));
                options.AddPolicy("AdminOrStudentOrOrganizationAdmin", policy => policy.RequireRole("Admin", "Student", "OrganizationAdmin"));
                options.AddPolicy("TeacherOrStaffOrOrganizationAdmin", policy => policy.RequireRole("Teacher", "Staff", "OrganizationAdmin"));
                options.AddPolicy("TeacherOrStudentOrOrganizationAdmin", policy => policy.RequireRole("Teacher", "Student", "OrganizationAdmin"));
                options.AddPolicy("StaffOrStudentOrOrganizationAdmin", policy => policy.RequireRole("Staff", "Student", "OrganizationAdmin"));

                options.AddPolicy("AdminOrTeacherOrStaffOrStudent", policy => policy.RequireRole("Admin", "Teacher", "Staff", "Student"));
                options.AddPolicy("AdminOrTeacherOrStaffOrOrganizationAdmin", policy => policy.RequireRole("Admin", "Teacher", "Staff", "OrganizationAdmin"));
                options.AddPolicy("AdminOrTeacherOrStudentOrOrganizationAdmin", policy => policy.RequireRole("Admin", "Teacher", "Student", "OrganizationAdmin"));
                options.AddPolicy("AdminOrStaffOrStudentOrOrganizationAdmin", policy => policy.RequireRole("Admin", "Staff", "Student", "OrganizationAdmin"));
                options.AddPolicy("TeacherOrStaffOrStudentOrOrganizationAdmin", policy => policy.RequireRole("Teacher", "Staff", "Student", "OrganizationAdmin"));

                // All authenticated users
                options.AddPolicy(
                    "AllRoles",
                    policy => policy.RequireRole("Admin", "Teacher", "Staff", "Student", "OrganizationAdmin")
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

                // Convert JSON { redirect_url: "..." } from downstream into 302 redirect for selected routes
                proxyPipeline.Use(async (context, next) =>
                {
                    // Only apply to the specific OAuth routes
                    var path = context.Request.Path.Value ?? string.Empty;
                    var applies = path.Equals("/api/invitations/accept-oauth", StringComparison.OrdinalIgnoreCase)
                                  || path.Equals("/api/auth/google/callback", StringComparison.OrdinalIgnoreCase);

                    if (!applies)
                    {
                        await next().ConfigureAwait(false);
                        return;
                    }

                    var originalBody = context.Response.Body;
                    await using var buffer = new MemoryStream();
                    context.Response.Body = buffer;

                    try
                    {
                        await next().ConfigureAwait(false);

                        buffer.Position = 0;
                        if (buffer.Length == 0)
                        {
                            buffer.Position = 0;
                            await buffer.CopyToAsync(originalBody, context.RequestAborted).ConfigureAwait(false);
                            return;
                        }

                        // Only inspect JSON responses
                        var contentType = context.Response.ContentType ?? string.Empty;
                        if (!contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
                        {
                            buffer.Position = 0;
                            await buffer.CopyToAsync(originalBody, context.RequestAborted).ConfigureAwait(false);
                            return;
                        }

                        try
                        {
                            buffer.Position = 0;
                            using var doc = await JsonDocument.ParseAsync(buffer, cancellationToken: context.RequestAborted).ConfigureAwait(false);

                            string? redirectUrl = null;

                            // root.redirect_url
                            if (doc.RootElement.TryGetProperty("redirect_url", out var redirectPropSnake)
                                && redirectPropSnake.ValueKind == JsonValueKind.String)
                            {
                                redirectUrl = redirectPropSnake.GetString();
                            }
                            // root.redirectUrl
                            else if (doc.RootElement.TryGetProperty("redirectUrl", out var redirectPropCamel)
                                && redirectPropCamel.ValueKind == JsonValueKind.String)
                            {
                                redirectUrl = redirectPropCamel.GetString();
                            }
                            // data.redirect_url
                            else if (doc.RootElement.TryGetProperty("data", out var dataNode)
                                     && dataNode.ValueKind == JsonValueKind.Object
                                     && dataNode.TryGetProperty("redirect_url", out var dataRedirectSnake)
                                     && dataRedirectSnake.ValueKind == JsonValueKind.String)
                            {
                                redirectUrl = dataRedirectSnake.GetString();
                            }
                            // data.redirectUrl
                            else if (doc.RootElement.TryGetProperty("data", out dataNode)
                                     && dataNode.ValueKind == JsonValueKind.Object
                                     && dataNode.TryGetProperty("redirectUrl", out var dataRedirectCamel)
                                     && dataRedirectCamel.ValueKind == JsonValueKind.String)
                            {
                                redirectUrl = dataRedirectCamel.GetString();
                            }

                            if (!string.IsNullOrWhiteSpace(redirectUrl))
                            {
                                context.Response.Clear();
                                context.Response.StatusCode = StatusCodes.Status302Found;
                                context.Response.Headers["Location"] = redirectUrl!;
                                return;
                            }
                        }
                        catch
                        {
                            // Ignore invalid JSON and fall through to normal response
                        }

                        // Fall back to original downstream response
                        buffer.Position = 0;
                        await buffer.CopyToAsync(originalBody, context.RequestAborted).ConfigureAwait(false);
                    }
                    finally
                    {
                        context.Response.Body = originalBody;
                    }
                });
            });

            app.MapHealthChecks("/health");

            app.MapGet("/", () => "API Gateway is running");

            app.Run();
        }
    }
}
