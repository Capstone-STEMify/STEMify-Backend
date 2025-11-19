using Microsoft.Extensions.Hosting;
using STEMifyBackend.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);


if (builder.ExecutionContext.IsRunMode && builder.Environment.IsDevelopment())
{
    builder.AddDockerComposeEnvironment("docker-env");
}
builder.AddApplicationServices();

builder.Build().Run();
