using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using ApiGateway.Extensions;
using ApiGateway.Middleware;
using Business.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using ProxyService.Extensions;
using System.Collections.Generic;

namespace ApiGateway;

public class Program
{
    public static void Main(string[] args)
    {
        // Enable unencrypted HTTP/2 (h2c) to allow internal gRPC calls over http://
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        var builder = WebApplication.CreateBuilder(args);

        // When running inside Azure Container Apps, route gRPC traffic directly to the
        // internal Classroom service DNS instead of the public ingress FQDN.
        //console log for azure container apps environment id if it exist 
        Console.WriteLine($"🔧 API Gateway - Azure Container Apps Environment ID: {Environment.GetEnvironmentVariable("AZURE_CONTAINER_APPS_ENVIRONMENT_ID")}");

        if (!builder.Environment.IsDevelopment() &&
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AZURE_CONTAINER_APPS_ENVIRONMENT_ID")))
        {
            const string internalClassroomUrl = "http://classroom-api:7777";
            const string internalResourceUrl = "http://resource-api:7777";
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["GrpcClassroomUrl"] = internalClassroomUrl,
                ["GrpcResourceUrl"] = internalResourceUrl,
            });
            Console.WriteLine($"🔧 API Gateway - Internal gRPC routing enabled. GrpcClassroomUrl → {internalClassroomUrl}");
            Console.WriteLine($"🔧 API Gateway - Internal gRPC routing enabled. GrpcResourceUrl → {internalResourceUrl}");
        }

        // Add services to the container.
        if (!builder.Environment.IsDevelopment())
        {
            builder.WebHost.ConfigureKestrel(options =>
            {
                var port = builder.Configuration.GetValue("PORT", 8080);
                var httpPorts = builder.Configuration.GetValue("ASPNETCORE_HTTP_PORTS", "8080");
                var httpsPorts = builder.Configuration.GetValue("ASPNETCORE_HTTPS_PORTS", "");

                Console.WriteLine($"🔧 API Gateway - Port configuration:");
                Console.WriteLine($"  PORT: {port}");
                Console.WriteLine($"  ASPNETCORE_HTTP_PORTS: {httpPorts}");
                Console.WriteLine($"  ASPNETCORE_HTTPS_PORTS: {httpsPorts}");

                // Configure endpoint to support both HTTP/1.1 and HTTP/2
                options.ListenAnyIP(
                    port,
                    listenOptions =>
                    {
                        listenOptions.Protocols = HttpProtocols.Http1AndHttp2;

                        // Enable HTTP/2 without TLS for Azure Container Apps
                        // This is required for gRPC in Azure Container Apps environment
                        listenOptions.UseConnectionLogging();

                        Console.WriteLine(
                            $"🔧 API Gateway - Configured endpoint on port {port} with protocols: {listenOptions.Protocols}"
                        );
                    }
                );

                // Additional configuration for production environment
                // Configure limits for production
                options.Limits.MaxConcurrentConnections = 1000;
                options.Limits.MaxConcurrentUpgradedConnections = 100;
                options.Limits.MaxRequestBodySize = 30_000_000; // 30MB
                options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);

                Console.WriteLine("🔧 API Gateway - Kestrel limits configured for production");
            });
        }
        else
        {
            Console.WriteLine(
                "🔧 API Gateway - Development mode: Using default Kestrel configuration"
            );
        }

        // 🔧 Enhanced logging configuration for API Gateway
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();

        // Enable detailed logging for gRPC clients and HTTP
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting", LogLevel.Information);
        builder.Logging.AddFilter("Microsoft.AspNetCore.Mvc", LogLevel.Information);
        builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Information);
        builder.Logging.AddFilter("Grpc.Net.Client", LogLevel.Debug);
        builder.Logging.AddFilter("Business.BusinessServices", LogLevel.Information);
        builder.Logging.AddFilter("ProxyService.Proxy", LogLevel.Information);

        Console.WriteLine(
            $"🔧 API Gateway - Enhanced logging configured for environment: {builder.Environment.EnvironmentName}"
        );
        Console.WriteLine(
            $"🔧 API Gateway - Kestrel dual protocol: {(!builder.Environment.IsDevelopment() ? "ENABLED" : "DISABLED (Development)")}"
        );

        // 🧪 TESTING CONFIGURATION
        Console.WriteLine("🧪 ===== TESTING MODE: CLASSROOM ONLY =====");
        Console.WriteLine("📝 Controllers commented out for testing:");
        Console.WriteLine("   - CourseController, CategoryController, AgeRangeController");
        Console.WriteLine("   - SkillController, StandardController, LessonController");
        Console.WriteLine("   - SectionController, ContentController, QuizController");
        Console.WriteLine("   - QuestionController, AnswerController, NotificationController");
        Console.WriteLine("✅ Active Controllers:");
        Console.WriteLine("   - ClassroomController, ClassroomResourcesController");
        Console.WriteLine("   - EnrollmentsController, StudentProgressController");
        Console.WriteLine("🔧 Using AddClassroomBusinessServices() & AddClassroomGrpcClients()");
        Console.WriteLine("🧪 ==========================================");

        builder
            .Services.AddControllers()
            .AddJsonOptions(opts =>
            {
                opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddApiServices(builder.Configuration);

        // ⚠️ TESTING: Only register Classroom-related gRPC clients
        // builder.Services.AddGrpcClients(builder.Configuration);
        builder.Services.AddClassroomGrpcClients(builder.Configuration);

        // ⚠️ TESTING: Only register Classroom-related business services
        // builder.Services.AddBusinessServices(builder.Configuration);
        builder.Services.AddClassroomBusinessServices(builder.Configuration);

        builder.Services.AddHealthChecks();

        builder.Services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter(
                "Fixed",
                opt =>
                {
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.PermitLimit = 5; // Allow 5 requests per minute
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 0; // No queueing
                }
            );
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors("customPolicy");

        app.UseMiddleware<ErrorWrappingApiMiddleware>();

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseRateLimiter();

        app.MapControllers();

        app.Run();
    }
}
