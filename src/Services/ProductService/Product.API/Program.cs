using Microsoft.EntityFrameworkCore;
using Product.API.Extensions;
using Product.API.Services;
using Product.Application.Extensions;
using Product.Infrastructure.Extensions;
using Product.Infrastructure.Persistence;

namespace Product.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        builder.AddNpgsqlDbContext<ProductDbContext>(
            "stemifyproduct",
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
            }
        );

        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddInfrastructureServices(builder.Configuration);
        builder.Services.AddApiServices(builder.Configuration);

        builder.Services.AddGrpcSwagger();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Product Service API",
                Version = "v1",
                Description = "gRPC service with HTTP/JSON transcoding"
            });
        });

        // Add services to the container.
        builder.Services.AddGrpc().AddJsonTranscoding();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Service v1");
            c.RoutePrefix = "swagger";
        });

        app.MapDefaultEndpoints();

        app.MapHealthChecks("/health/ready");
        app.MapHealthChecks("/health/live");

        app.MapGrpcService<EducationalProductGrpcService>();
        app.MapGrpcService<PlanProductGrpcService>();
        app.MapGrpcService<KitProductGrpcService>();
        app.MapGrpcService<ComponentGrpcService>();
        app.MapGrpcService<ProductGrpcService>();
        app.MapGrpcService<KitComponentGrpcService>();
        app.MapGrpcService<InventoryReservationGrpcService>();

        //app.UseAuthentication();
        //app.UseAuthorization();

        // Configure the HTTP request pipeline.
        app.MapGet(
            "/",
            () =>
                "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909"
        );

        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var notificationDbContext = services.GetRequiredService<ProductDbContext>();
            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                await notificationDbContext.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "A message occurred during migration");
            }
        }
        await app.RunAsync();
    }
}