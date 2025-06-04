using Resource.API.Extensions;
using Resource.API.Services;
using Resource.Application.Extensions;
using Resource.Infrastructure.Extensions;

namespace Resource.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddInfrastructureServices(builder.Configuration);
        builder.Services.AddApiServices(builder.Configuration);

        var app = builder.Build();

        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline.
        app.MapGrpcService<CourseGrpcService>();
        app.MapGrpcService<AgeRangeGrpcService>();
        app.MapGrpcService<CategoryGrpcService>();
        app.MapGrpcService<SkillGrpcService>();
        app.MapGrpcService<StandardGrpcService>();

        app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

        app.Run();
    }
}