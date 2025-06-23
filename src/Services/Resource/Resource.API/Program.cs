using MassTransit;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Resource.API.Extensions;
using Resource.API.Services;
using Resource.Application.Extensions;
using Resource.Infrastructure.Extensions;
using Resource.Infrastructure.Persistence;

namespace Resource.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        // Configure Kestrel for dual protocol support (HTTP/1.1 and HTTP/2)
        builder.WebHost.ConfigureKestrel(options =>
        {
            var port = builder.Configuration.GetValue("PORT", 8080);

            // Configure endpoint to support both HTTP/1.1 and HTTP/2
            options.ListenAnyIP(port, listenOptions =>
            {
                listenOptions.Protocols = HttpProtocols.Http1AndHttp2;

                // Enable HTTP/2 without TLS for Azure Container Apps
                // This is required for gRPC in Azure Container Apps environment
                listenOptions.UseConnectionLogging();
            });

            // Additional configuration for production environment
            if (!builder.Environment.IsDevelopment())
            {
                // Configure limits for production
                options.Limits.MaxConcurrentConnections = 1000;
                options.Limits.MaxConcurrentUpgradedConnections = 100;
                options.Limits.MaxRequestBodySize = 30_000_000; // 30MB
                options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
            }
        });

        builder.AddNpgsqlDbContext<ResourceDbContext>("stemifyresource",
           configureSettings: settings =>
           {
               settings.CommandTimeout = 30;
           },
           configureDbContextOptions: options =>
           {
               options.UseNpgsql(npgsqlOptions =>
               {
                   npgsqlOptions.EnableRetryOnFailure(
                      maxRetryCount: 5,
                      maxRetryDelay: TimeSpan.FromSeconds(10),
                      errorCodesToAdd: null
                   );
               });
               if (builder.Environment.IsDevelopment())
               {
                   options.EnableSensitiveDataLogging();
                   options.EnableDetailedErrors();
               }
           });

        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddInfrastructureServices(builder.Configuration);
        builder.Services.AddApiServices(builder.Configuration);

        // Configure gRPC services with proper options
        builder.Services.AddGrpc(options =>
        {
            options.EnableDetailedErrors = builder.Environment.IsDevelopment();
            options.MaxReceiveMessageSize = 4 * 1024 * 1024; // 4MB
            options.MaxSendMessageSize = 4 * 1024 * 1024; // 4MB
        });

        builder.Services.AddMassTransit(x =>
        {
            x.AddConsumersFromNamespaceContaining<Consumers.CourseCreatedConsumer>();

            x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("course", false));

            x.UsingRabbitMq(
                (context, cfg) =>
                {
                    cfg.Host(
                        builder.Configuration["RabbitMq:Host"] ?? "localhost",
                        "/",
                        h =>
                        {
                            h.Username(builder.Configuration.GetValue("RabbitMQ:Username", "guest"));
                            h.Password(builder.Configuration.GetValue("RabbitMQ:Password", "guest"));
                        }
                    );

                    cfg.ReceiveEndpoint(
                        "resource-course-created",
                        e =>
                        {
                            // Retry consume company created failed
                            e.UseMessageRetry(r => r.Interval(5, 5));

                            e.ConfigureConsumer<Consumers.CourseCreatedConsumer>(context);
                        }
                    );

                    cfg.ConfigureEndpoints(context);
                }
            );
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline.
        // Add gRPC services - these will automatically handle HTTP/2 requests
        app.MapGrpcService<CourseGrpcService>();
        app.MapGrpcService<AgeRangeGrpcService>();
        app.MapGrpcService<CategoryGrpcService>();
        app.MapGrpcService<SkillGrpcService>();
        app.MapGrpcService<StandardGrpcService>();
        app.MapGrpcService<LessonGrpcService>();
        app.MapGrpcService<ContentGrpcService>();
        app.MapGrpcService<AnswerGrpcService>();
        app.MapGrpcService<QuestionGrpcService>();
        app.MapGrpcService<SectionGrpcService>();
        app.MapGrpcService<QuizGrpcService>();

        // Add HTTP endpoints for HTTP/1.1 requests on specific routes to avoid conflicts
        app.MapGet("/api/info", () => new
        {
            Service = "Resource API",
            Status = "Running",
            Protocols = new[] { "HTTP/1.1", "HTTP/2 (gRPC)" },
            Endpoints = new
            {
                Health = "/health",
                Ready = "/ready",
                Info = "/api/info"
            },
            GrpcServices = new[]
            {
                "resource.CourseService",
                "resource.AgeRangeService",
                "resource.CategoryService",
                "resource.SkillService",
                "resource.StandardService",
                "resource.LessonService",
                "resource.ContentService",
                "resource.AnswerService",
                "resource.QuestionService",
                "resource.SectionService",
                "resource.QuizService"
            }
        }).WithDisplayName("Service Information");

        // Add health check endpoints for both protocols
        app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTimeOffset.UtcNow })
           .WithDisplayName("Health Check");

        app.MapGet("/ready", () => new { Status = "Ready", Timestamp = DateTimeOffset.UtcNow })
           .WithDisplayName("Readiness Check");

        // Safe database initialization with retry logic (similar to Identity service approach)
        _ = Task.Run(async () =>
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var resourceDbContext = services.GetRequiredService<ResourceDbContext>();
            var resourceDbSeed = scope.ServiceProvider.GetRequiredService<ResourceDbContextSeed>();
            var logger = services.GetRequiredService<ILogger<Program>>();

            const int maxRetries = 10;
            const int retryDelayMs = 5000;

            for (int retryCount = 1; retryCount <= maxRetries; retryCount++)
            {
                try
                {
                    logger.LogInformation("🔄 Resource API - Database initialization attempt {RetryCount}/{MaxRetries}...", retryCount, maxRetries);

                    // Wait a bit for PostgreSQL to be ready
                    if (retryCount == 1)
                    {
                        await Task.Delay(10000); // Initial wait
                    }

                    // Test connection first
                    await resourceDbContext.Database.OpenConnectionAsync();
                    await resourceDbContext.Database.CloseConnectionAsync();

                    // Migrate changes to the database
                    await resourceDbContext.Database.MigrateAsync();
                    logger.LogInformation("✅ Resource API - Database migrations completed");

                    // Seed the database with data
                    await resourceDbSeed.SeedAsync();
                    logger.LogInformation("✅ Resource API - Database seeding completed");

                    logger.LogInformation("🎉 Resource API - Database initialization successful!");
                    return;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "⚠️ Resource API - Database initialization attempt {RetryCount} failed: {Message}", retryCount, ex.Message);

                    if (retryCount < maxRetries)
                    {
                        logger.LogInformation("⏳ Resource API - Retrying in {Delay} seconds...", retryDelayMs / 1000);
                        await Task.Delay(retryDelayMs);
                    }
                    else
                    {
                        logger.LogError(ex, "🔥 Resource API - Database initialization failed after {MaxRetries} attempts. Service will start but data may not be available.", maxRetries);
                    }
                }
            }
        });

        await app.RunAsync();
    }
}
