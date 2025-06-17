using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using ApiGateway.Extensions;
using ApiGateway.Middleware;
using Business.Extensions;
using CacheRedis.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using ProxyService.Extensions;

namespace ApiGateway;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder
            .Services.AddControllers()
            .AddJsonOptions(opts =>
            {
                opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddApiServices(builder.Configuration);
        builder.Services.AddRedisCaching(builder.Configuration);
        builder.Services.AddGrpcClients(builder.Configuration);
        builder.Services.AddBusinessServices(builder.Configuration);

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

        app.UseAuthorization();

        app.UseRateLimiter();

        app.MapControllers();

        app.Run();
    }
}
