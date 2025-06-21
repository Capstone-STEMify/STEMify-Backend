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

        // Add database initialization services
        builder.Services.AddSingleton<DatabaseInitializationService>();
        builder.Services.AddHostedService<DatabaseInitializationHostedService>();

        // Add health checks with database initialization check
        builder.Services.AddHealthChecks()
            .AddCheck<DatabaseInitializationHealthCheck>("database_init");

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

        // Map health check endpoints
        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            Predicate = check => check.Name == "database_init"
        });

        // Remove the old synchronous database initialization - now handled by background service
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("🎯 Resource API starting - database initialization will run in background");

        await app.RunAsync();
    }
}
