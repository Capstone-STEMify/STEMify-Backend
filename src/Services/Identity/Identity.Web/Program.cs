using Identity.Web.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

namespace Identity.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure all services using extension methods
        builder.ConfigureServices();
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });
        var app = builder.Build();

        // Configure middleware pipeline using extension methods
        app.ConfigurePipeline();

        await app.RunAsync();
    }
}
