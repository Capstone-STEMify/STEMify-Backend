using Classroom.API.Extensions;
using Classroom.API.Services;
using Classroom.Application.Extensions;
using Classroom.Infrastructure.Extensions;
using Classroom.Infrastructure.Persistence;
using Infrastructure.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();

builder.AddNpgsqlDbContext<ClassroomDbContext>("stemifyclassroom",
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

builder
    .Services.AddApiServices(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration);

// Add database initialization services
builder.Services.AddSingleton<DatabaseInitializationService>();
builder.Services.AddHostedService<DatabaseInitializationHostedService>();

// Add health checks with database initialization check
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseInitializationHealthCheck>("database_init");

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorWrappingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<ClassroomGrpcService>();
app.MapGrpcService<EnrollmentGrpcService>();

app.MapControllers();

// Map health check endpoints
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Name == "database_init"
});

// Remove the old synchronous database initialization - now handled by background service
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("🎯 Classroom API starting - database initialization will run in background");

app.Run();
