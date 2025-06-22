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

// Create a scope and call the service manually
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var classroomDbContext = services.GetRequiredService<ClassroomDbContext>();
var classroomDbSeed = scope.ServiceProvider.GetRequiredService<ClassroomDbContextSeed>();
var logger = services.GetRequiredService<ILogger<Program>>();

try
{
    // Migrate changes to the database
    await classroomDbContext.Database.MigrateAsync();

    // Seed the database with data
    await classroomDbSeed.SeedAsync();
}
catch (Exception ex)
{
    logger.LogError(ex, "A message occured during migration");
}

app.Run();
