using ApiGateway.Extensions;
using ApiGateway.Middleware;

namespace ApiGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add YARP from configuration
            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddApiServices(builder.Configuration);

            builder.Services.AddHealthChecks();

            var app = builder.Build();

            app.UseCors("customPolicy");

            app.UseMiddleware<ErrorWrappingApiMiddleware>();
            app.UseMiddleware<ApiResultWrappingMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            // Map YARP
            app.MapReverseProxy();

            // Optional test endpoint
            app.MapGet("/", () => "API Gateway is running");

            app.Run();
        }
    }
}