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
app.MapGrpcService<ClassroomResourceGrpcService>();

app.MapControllers();

// Safe database initialization with retry logic (similar to Identity service approach)
_ = Task.Run(async () =>
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var classroomDbContext = services.GetRequiredService<ClassroomDbContext>();
    var classroomDbSeed = scope.ServiceProvider.GetRequiredService<ClassroomDbContextSeed>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    const int maxRetries = 10;
    const int retryDelayMs = 5000;

    for (int retryCount = 1; retryCount <= maxRetries; retryCount++)
    {
        try
        {
            logger.LogInformation("🔄 Classroom API - Database initialization attempt {RetryCount}/{MaxRetries}...", retryCount, maxRetries);

            // Wait a bit for PostgreSQL to be ready
            if (retryCount == 1)
            {
                await Task.Delay(10000); // Initial wait
            }

            // Test connection first
            //await classroomDbContext.Database.OpenConnectionAsync();
            //await classroomDbContext.Database.CloseConnectionAsync();

            // Migrate changes to the database
            await classroomDbContext.Database.MigrateAsync();
            logger.LogInformation("✅ Classroom API - Database migrations completed");

            // Seed the database with data
            await classroomDbSeed.SeedAsync();
            logger.LogInformation("✅ Classroom API - Database seeding completed");

            logger.LogInformation("🎉 Classroom API - Database initialization successful!");
            return;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "⚠️ Classroom API - Database initialization attempt {RetryCount} failed: {Message}", retryCount, ex.Message);

            if (retryCount < maxRetries)
            {
                logger.LogInformation("⏳ Classroom API - Retrying in {Delay} seconds...", retryDelayMs / 1000);
                await Task.Delay(retryDelayMs);
            }
            else
            {
                logger.LogError(ex, "🔥 Classroom API - Database initialization failed after {MaxRetries} attempts. Service will start but data may not be available.", maxRetries);
            }
        }
    }
});

app.Run();
