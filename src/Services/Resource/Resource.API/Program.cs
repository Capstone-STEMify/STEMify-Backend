using MassTransit;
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

        app.MapGet(
            "/",
            () =>
                "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909"
        );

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
